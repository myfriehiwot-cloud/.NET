using System.ComponentModel.DataAnnotations;

namespace CCI.Application.DTOs.Role;

public class CreateRoleRequest
{
    [Required(ErrorMessage = "Role name is required")]
    [MinLength(2, ErrorMessage = "Role name must be at least 2 characters")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required")]
    public string Description { get; set; } = string.Empty;

    public List<long> PrivilegeIds { get; set; } = new();
}

public class UpdateRoleRequest
{
    [Required(ErrorMessage = "Role name is required")]
    [MinLength(2, ErrorMessage = "Role name must be at least 2 characters")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required")]
    public string Description { get; set; } = string.Empty;
}

public class RoleDTO
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsSystemRole { get; set; }
    public List<PrivilegeDTO> Privileges { get; set; } = new();
    public DateTime CreatedAt { get; set; }
}

// Add this to fix the PrivilegeDTO error
public class PrivilegeDTO
{
    public long Id { get; set; }
    public string Action { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Module { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}