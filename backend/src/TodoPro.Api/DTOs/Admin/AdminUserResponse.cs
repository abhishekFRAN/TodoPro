namespace TodoPro.Api.DTOs.Admin;

public class AdminUserResponse
{
    public string UserId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = "USER";
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}
