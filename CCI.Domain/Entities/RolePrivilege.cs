namespace CCI.Domain.Entities;

public class RolePrivilege : BaseEntity
{
    public long Id { get; set; }
    public long RoleId { get; set; }
    public long PrivilegeId { get; set; }

    public virtual Role Role { get; set; } = null!;
    public virtual Privilege Privilege { get; set; } = null!;
}