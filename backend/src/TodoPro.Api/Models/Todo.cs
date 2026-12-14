using System.Security.Cryptography.X509Certificates;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace TodoPro.Api.Models;

public class Todo
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id {get;set;}
    [BsonRepresentation(BsonType.ObjectId)]
    public string UserId {get;set;} = string.Empty;

    public string Title {get;set;} = string.Empty;

    public string? Description {get;set;}

    [BsonRepresentation(BsonType.String)]
    public TodoStatus Status {get;set;} = TodoStatus.Pending;

    [BsonRepresentation(BsonType.String)]
    public TodoPriority Priority {get;set;} = TodoPriority.Medium;

    public DateTime? DueDate {get;set;}

    public bool IsDeleted {get;set;} = false;

    public DateTime? DeletedAt {get;set;}

    public DateTime? CreatedAt {get;set;} = DateTime.UtcNow;

    public DateTime UpdatedAt {get;set;} = DateTime.UtcNow;

    public DateTime? CompletedAt {get;set;}

    
}