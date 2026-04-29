namespace CCI.Domain.Entities;

public class Role : BaseEntity
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsSystemRole { get; set; } = false;

    public virtual ICollection<RolePrivilege> RolePrivileges { get; set; } = new List<RolePrivilege>();
    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}