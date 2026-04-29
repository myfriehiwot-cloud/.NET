using System.ComponentModel.DataAnnotations;

namespace CCI.Application.DTOs.Auth;

public class LoginRequest
{
    [Required]
    [EmailAddress]
    public string UserEmail { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}