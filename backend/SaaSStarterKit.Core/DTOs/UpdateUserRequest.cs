using SaaSStarterKit.Core.Enums;

namespace SaaSStarterKit.Core.DTOs;

public class UpdateUserRequest
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public UserRole? Role { get; set; }
    public bool? IsActive { get; set; }
}
