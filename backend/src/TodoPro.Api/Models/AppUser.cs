using MongoDB.Bson.Serialization.Attributes;

namespace TodoPro.Api.Models;

public class AppUser
{
    [BsonId]   // ye mark karta hai iis document ka primary identifier ie _id in Mdb
    [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
    public string? Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

}