using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace TodoPro.Api.Models;

public static class AppRoles
{
    public const string User = "USER";
    public const string Admin = "ADMIN";
}

public class AppUser
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = AppRoles.User;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}