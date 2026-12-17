using System.Security.Cryptography.X509Certificates;
using MongoDB.Driver;
using TodoPro.Api.DTOs;
using TodoPro.Api.Models;

namespace TodoPro.Api.Services;

public class TodoService
{
    private readonly IMongoCollection<Todo> _todos;
    // private const string DevelopmentUserId = "000000000000000000000001";
    private readonly ICurrentUserService _currentUser;

    public TodoService(IMongoCollection<Todo> todos, ICurrentUserService currentUser)
    {
        _todos = todos;
        _currentUser = currentUser;
    }
    public async Task<Todo> CreateAsync(CreateTodoRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            throw new ArgumentException("Title is required.");

        var todo = new Todo
        {
            // UserId = DevelopmentUserId,
            UserId = _currentUser.UserId,
            Title = request.Title.Trim(),
            Description = request.Description,
            Priority = request.Priority,
            DueDate = request.DueDate,
            Status = TodoStatus.Pending,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            IsDeleted = false
        };
        await _todos.InsertOneAsync(todo);
        return todo;
    }

    public async Task<List<Todo>> GetAllAsync()
    {
        return await _todos
        .Find(x => x.UserId == _currentUser.UserId && !x.IsDeleted)
        .ToListAsync();
    }

    public async Task<Todo?> GetByIdAsync(string id)
    {
        return await _todos.Find(x =>
        x.Id == id &&
        x.UserId == _currentUser.UserId &&
        !x.IsDeleted
        ).FirstOrDefaultAsync();
    }

    public async Task<bool> UpdateAsync(string id, UpdateTodoRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            throw new ArgumentException("Title is required.");
        }
        var filter = Builders<Todo>.Filter.And(
            Builders<Todo>.Filter.Eq(x => x.Id, id),
            Builders<Todo>.Filter.Eq(x => x.UserId, _currentUser.UserId),
            Builders<Todo>.Filter.Eq(x => x.IsDeleted, false)
        );

        var update = Builders<Todo>.Update
        .Set(x => x.Title, request.Title.Trim())
        .Set(x => x.Description, request.Description)
        .Set(x => x.Priority, request.Priority)
        .Set(x => x.Status, request.Status)
        .Set(x => x.DueDate, request.DueDate)
        .Set(x => x.UpdatedAt, DateTime.UtcNow);

        var result = await _todos.UpdateOneAsync(filter, update);
        return result.MatchedCount > 0;
    }

    public async Task<bool> SoftDeleteAsync(string id)
    {
        var filter = Builders<Todo>.Filter.And(
           Builders<Todo>.Filter.Eq(x => x.Id, id),
           Builders<Todo>.Filter.Eq(x => x.UserId, _currentUser.UserId),
           Builders<Todo>.Filter.Eq(x => x.IsDeleted, false)
       );
        var update = Builders<Todo>.Update
           .Set(x => x.IsDeleted, true)
           .Set(x => x.DeletedAt, DateTime.UtcNow);

        var result = await _todos.UpdateOneAsync(filter, update);

        return result.MatchedCount > 0;
    }

    public async Task<bool> RestoreAsync(string id)
    {
        var filter = Builders<Todo>.Filter.And(
           Builders<Todo>.Filter.Eq(x => x.Id, id),
           Builders<Todo>.Filter.Eq(x => x.UserId, _currentUser.UserId),
           Builders<Todo>.Filter.Eq(x => x.IsDeleted, true)
       );

        var update = Builders<Todo>.Update
            .Set(x => x.IsDeleted, false)
            .Set(x => x.DeletedAt, null);

        var result = await _todos.UpdateOneAsync(filter, update);
        return result.MatchedCount > 0;
    }


    public async Task<PagedResult<Todo>> GetAllAsync(
        TodoQueryParameters parameters)
    {
        var page = Math.Max(parameters.Page, 1);
        var pageSize = Math.Clamp(parameters.PageSize, 1, 100);

        // const string developmentUserId = "000000000000000000000001";

        var filter = Builders<Todo>.Filter.And(
            Builders<Todo>.Filter.Eq(x => x.UserId, _currentUser.UserId),
            Builders<Todo>.Filter.Eq(x => x.IsDeleted, false)
        );

        if (!string.IsNullOrWhiteSpace(parameters.Search))
        {
            var searchText = System.Text.RegularExpressions.Regex.Escape(
                parameters.Search.Trim()
            );

            var searchFilter = Builders<Todo>.Filter.Or(
                Builders<Todo>.Filter.Regex(
                    x => x.Title,
                    new MongoDB.Bson.BsonRegularExpression(searchText, "i")
                ),
                Builders<Todo>.Filter.Regex(
                    x => x.Description,
                    new MongoDB.Bson.BsonRegularExpression(searchText, "i")
                )
            );

            filter &= searchFilter;
        }

        if (parameters.Status.HasValue)
        {
            filter &= Builders<Todo>.Filter.Eq(
                x => x.Status,
                parameters.Status.Value
            );
        }

        if (parameters.Priority.HasValue)
        {
            filter &= Builders<Todo>.Filter.Eq(
                x => x.Priority,
                parameters.Priority.Value
            );
        }

        var sort = parameters.SortBy.ToLowerInvariant() switch
        {
            "title" => parameters.SortDirection.Equals(
                "asc", StringComparison.OrdinalIgnoreCase)
                ? Builders<Todo>.Sort.Ascending(x => x.Title)
                : Builders<Todo>.Sort.Descending(x => x.Title),

            "duedate" => parameters.SortDirection.Equals(
                "asc", StringComparison.OrdinalIgnoreCase)
                ? Builders<Todo>.Sort.Ascending(x => x.DueDate)
                : Builders<Todo>.Sort.Descending(x => x.DueDate),

            "priority" => parameters.SortDirection.Equals(
                "asc", StringComparison.OrdinalIgnoreCase)
                ? Builders<Todo>.Sort.Ascending(x => x.Priority)
                : Builders<Todo>.Sort.Descending(x => x.Priority),

            "updatedat" => parameters.SortDirection.Equals(
                "asc", StringComparison.OrdinalIgnoreCase)
                ? Builders<Todo>.Sort.Ascending(x => x.UpdatedAt)
                : Builders<Todo>.Sort.Descending(x => x.UpdatedAt),

            _ => parameters.SortDirection.Equals(
                "asc", StringComparison.OrdinalIgnoreCase)
                ? Builders<Todo>.Sort.Ascending(x => x.CreatedAt)
                : Builders<Todo>.Sort.Descending(x => x.CreatedAt)
        };
        var totalRecords = await _todos.CountDocumentsAsync(filter);

        var totalPages = (int)Math.Ceiling(
            totalRecords / (double)pageSize
        );

        var todos = await _todos
            .Find(filter)
            .Sort(sort)
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync();

        return new PagedResult<Todo>
        {
            Items = todos,
            TotalRecords = totalRecords,
            Page = page,
            PageSize = pageSize,
            TotalPage = totalPages,
            HasPreviousPage = page > 1,
            HasNextPage = page < totalPages
        };
    }

    public async Task<PagedResult<Todo>> GetTrashAsync(TodoQueryParameters parameters)
    {
        var page = Math.Max(parameters.Page, 1);
        var pageSize = Math.Clamp(parameters.PageSize, 1, 100);
        // const string developmentUserId = "000000000000000000000001";

        var filter = Builders<Todo>.Filter.And(
       Builders<Todo>.Filter.Eq(x => x.UserId, _currentUser.UserId),
       Builders<Todo>.Filter.Eq(x => x.IsDeleted, true)
   );
        if (!string.IsNullOrWhiteSpace(parameters.Search))
        {
            var searchText = System.Text.RegularExpressions.Regex.Escape(
                parameters.Search.Trim()
            );
            var searchFilter = Builders<Todo>.Filter.Or(
               Builders<Todo>.Filter.Regex(
                   x => x.Title,
                   new MongoDB.Bson.BsonRegularExpression(searchText, "i")
               ),
               Builders<Todo>.Filter.Regex(
                   x => x.Description,
                   new MongoDB.Bson.BsonRegularExpression(searchText, "i")
               )
           );

            filter &= searchFilter;
        }

        var totalRecords = await _todos.CountDocumentsAsync(filter);
        var totalPages = (int)Math.Ceiling(
       totalRecords / (double)pageSize
   );
        var todos = await _todos
        .Find(filter)
        .SortByDescending(x => x.DeletedAt)
        .Skip((page - 1) * pageSize)
        .Limit(pageSize)
        .ToListAsync();

        return new PagedResult<Todo>
        {
            Items = todos,
            TotalRecords = totalRecords,
            Page = page,
            PageSize = pageSize,
            TotalPage = totalPages,
            HasPreviousPage = page > 1,
            HasNextPage = page < totalPages
        };

    }

    public async Task<bool> PermanentDeleteAsync(string id)
    {
        // const string developmentUserId = "000000000000000000000001";

        var filter = Builders<Todo>.Filter.And(
            Builders<Todo>.Filter.Eq(x => x.Id, id),
            Builders<Todo>.Filter.Eq(x => x.UserId, _currentUser.UserId),
            Builders<Todo>.Filter.Eq(x => x.IsDeleted, true)
        );

        var result = await _todos.DeleteOneAsync(filter);

        return result.DeletedCount > 0;
    }

}