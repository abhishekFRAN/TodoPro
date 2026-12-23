using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using TodoPro.Api.Common.Responses;
using TodoPro.Api.DTOs.Admin;
using TodoPro.Api.Models;
using TodoPro.Api.Services;

namespace TodoPro.Api.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "ADMIN")]
[AutoValidateAntiforgeryToken]
public class AdminController : ControllerBase
{
    private readonly IMongoCollection<AppUser> _users;
    private readonly IMongoCollection<Todo> _todos;
    private readonly RefreshTokenService _refreshTokens;
    private readonly ICurrentUserService _currentUser;
    public AdminController(IMongoDatabase database, RefreshTokenService refreshTokens, ICurrentUserService currentUser)
    {
        _users = database.GetCollection<AppUser>("Users");
        _todos = database.GetCollection<Todo>("todos");
        _refreshTokens = refreshTokens;
        _currentUser = currentUser;
    }

    [HttpGet("users")]
    public async Task<ApiResponse<List<AdminUserResponse>>> GetUsers([FromQuery] string? search = null)
    {
        var filter = Builders<AppUser>.Filter.Empty;
        if (!string.IsNullOrWhiteSpace(search))
        {
            var escaped = System.Text.RegularExpressions.Regex.Escape(
               search.Trim()
            );
            filter &= Builders<AppUser>.Filter.Regex(
                   x => x.Name,
                   new MongoDB.Bson.BsonRegularExpression(escaped, "i")
               ) | Builders<AppUser>.Filter.Regex(
                   x => x.Email,
                   new MongoDB.Bson.BsonRegularExpression(escaped, "i")
               );
        }


        var users = await _users
            .Find(filter)
            .SortByDescending(x => x.CreatedAt)
            .Limit(100)
            .ToListAsync();

        var result = users.Select(x => new AdminUserResponse
        {
            UserId = x.Id!,
            Name = x.Name,
            Email = x.Email,
            Role = string.IsNullOrWhiteSpace(x.Role) ? "USER" : x.Role.ToUpperInvariant(),
            IsActive = x.IsActive,
            CreatedAt = x.CreatedAt
        }).ToList();

        return ApiResponse<List<AdminUserResponse>>.Success(
            result,
            "Users fetched successfully."
        );
    }

    [HttpPatch("users/{id}/role")]
    public async Task<ApiResponse<bool>> UpdateRole(string id, UpdateUserRoleRequest request)
    {
        if (id == _currentUser.UserId)
            return ApiResponse<bool>.Failure(
                "You cannot change own role.",
                "SELF_ROLE_CHANGE"
            );
        var update = Builders<AppUser>.Update
           .Set(x => x.Role, request.Role);

        var result = await _users.UpdateOneAsync(
            x => x.Id == id,
            update
        );

        if (result.MatchedCount == 0)
            return ApiResponse<bool>.Failure(
                "User not found.",
                "USER_NOT_FOUND"
            );

        await _refreshTokens.RevokeAllForUserAsync(id);

        return ApiResponse<bool>.Success(
            true, "user role updated. The user must login again."
        );
    }

    [HttpPatch("users/{id}/status")]
    public async Task<ApiResponse<bool>> UpdateStatus(
        string id,
        UpdateUserStatusRequest request)
    {
        if (id == _currentUser.UserId)
            return ApiResponse<bool>.Failure(
                "You cannot deactivate your own account.",
                "SELF_DEACTIVATION"
            );

        var update = Builders<AppUser>.Update
            .Set(x => x.IsActive, request.IsActive);

        var result = await _users.UpdateOneAsync(
            x => x.Id == id,
            update
        );

        if (result.MatchedCount == 0)
            return ApiResponse<bool>.Failure(
                "User not found.",
                "USER_NOT_FOUND"
            );

        if (!request.IsActive)
            await _refreshTokens.RevokeAllForUserAsync(id);

        return ApiResponse<bool>.Success(
            true,
            "User status updated."
        );
    }

    [HttpGet("dashboard")]
    public async Task<ApiResponse<object>> GetDashboard()
    {
        var totalUsers = await _users.CountDocumentsAsync(
            Builders<AppUser>.Filter.Empty
        );
        var inactiveUsers = await _users.CountDocumentsAsync(
            x => x.IsActive == false
        );
        var activeUsers = totalUsers - inactiveUsers;

        var totalTodos = await _todos.CountDocumentsAsync(
            Builders<Todo>.Filter.Empty
        );

        return ApiResponse<object>.Success(
            new
            {
                totalUsers,
                activeUsers,
                inactiveUsers,
                totalTodos
            },
            "Admin Statistics fetched."
        );
    }
}