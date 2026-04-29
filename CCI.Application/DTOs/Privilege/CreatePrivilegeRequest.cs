using System.ComponentModel.DataAnnotations;

namespace CCI.Application.DTOs.Privilege;

public class CreatePrivilegeRequest
{
    [Required]
    public string Action { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    public string Module { get; set; } = "General";
}

public class UpdatePrivilegeRequest
{
    [Required]
    public string Action { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    public string? Module { get; set; }
}

public class PrivilegeDTO
{
    public long Id { get; set; }
    public string Action { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Module { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
