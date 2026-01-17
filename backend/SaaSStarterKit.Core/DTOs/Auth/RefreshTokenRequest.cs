using System.ComponentModel.DataAnnotations;

namespace SaaSStarterKit.Core.DTOs.Auth;

public class RefreshTokenRequest
{
    [Required]
    public string RefreshToken { get; set; } = string.Empty;
}
