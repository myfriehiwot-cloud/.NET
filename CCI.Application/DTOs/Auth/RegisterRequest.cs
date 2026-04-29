using System.ComponentModel.DataAnnotations;

namespace CCI.Application.DTOs.Auth;

public class RegisterRequest
{
    [Required]
    [MinLength(3)]
    public string UserName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string UserEmail { get; set; } = string.Empty;

    [Required]
    [MinLength(6)]
    public string Password { get; set; } = string.Empty;

    public string? ProfilePhoto { get; set; }
}