using System.ComponentModel.DataAnnotations;

namespace TodoPro.Api.DTOs.Admin;

public class UpdateUserRoleRequest
{
    [Required]
    [RegularExpression("^(USER|ADMIN)$")]
    public string Role { get; set; } = "USER";
}