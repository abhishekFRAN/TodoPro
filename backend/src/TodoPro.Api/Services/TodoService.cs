using MongoDB.Driver;
using TodoPro.Api.DTOs;
using TodoPro.Api.Models;

namespace TodoPro.Api.Services;

public class TodoService
{
    private readonly IMongoCollection<Todo> _todos;
    private const string DevelopmentUserId =
        "000000000000000000000001";

    public TodoService(IMongoCollection<Todo> todos)
    {
        _todos = todos;
    }
    public async Task<Todo> CreateAsync(CreateTodoRequest request)
    {
        if(string.IsNullOrWhiteSpace(request.Title))
        throw new ArgumentException("Title is required.");

        var todo = new Todo
        {
            UserId = DevelopmentUserId,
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
      .Find(x => x.UserId == DevelopmentUserId && !x.IsDeleted)
      .ToListAsync();
    }

    public async Task<Todo?> GetByIdAsync(string id)
    {
        return await _todos.Find(x =>
        x.Id == id &&
        x.UserId == DevelopmentUserId &&
        !x.IsDeleted
        ).FirstOrDefaultAsync();
    }

    public async Task<bool> UpdateAsync(string id, UpdateTodoRequest request)
    {
        if(string.IsNullOrWhiteSpace(request.Title))
        {
            throw new ArgumentException("Title is required.");
        }
        var filter = Builders<Todo>.Filter.And(
            Builders<Todo>.Filter.Eq(x => x.Id, id),
            Builders<Todo>.Filter.Eq(x=> x.UserId,DevelopmentUserId),
            Builders<Todo>.Filter.Eq(x => x.IsDeleted,false)
        );

        var update = Builders<Todo>.Update
        .Set(x => x.Title, request.Title.Trim())
        .Set(x=>x.Description,request.Description)
        .Set(x=>x.Priority,request.Priority)
        .Set(x=>x.Status,request.Status)
        .Set(x=>x.DueDate,request.DueDate)
        .Set(x=>x.UpdatedAt,DateTime.UtcNow);

        var result = await _todos.UpdateOneAsync(filter,update);
        return result.MatchedCount>0;
    }

    public async Task<bool> SoftDeleteAsync(string id)
    {
         var filter = Builders<Todo>.Filter.And(
            Builders<Todo>.Filter.Eq(x => x.Id, id),
            Builders<Todo>.Filter.Eq(x => x.UserId, DevelopmentUserId),
            Builders<Todo>.Filter.Eq(x => x.IsDeleted, false)
        );
         var update = Builders<Todo>.Update
            .Set(x => x.IsDeleted, true)
            .Set(x => x.DeletedAt, DateTime.UtcNow);

         var result = await _todos.UpdateOneAsync(filter,update);

         return result.MatchedCount>0;   
    }

    public async Task<bool> RestoreAsync(string id)
    {
         var filter = Builders<Todo>.Filter.And(
            Builders<Todo>.Filter.Eq(x => x.Id, id),
            Builders<Todo>.Filter.Eq(x => x.UserId, DevelopmentUserId),
            Builders<Todo>.Filter.Eq(x => x.IsDeleted, true)
        );

        var update = Builders<Todo>.Update
            .Set(x => x.IsDeleted, false)
            .Set(x => x.DeletedAt, null);
        
        var result = await _todos.UpdateOneAsync(filter,update);
        return result.MatchedCount>0;
    }
}