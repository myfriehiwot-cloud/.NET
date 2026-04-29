namespace CCI.Domain.Entities;

public class UserRole : BaseEntity
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public long RoleId { get; set; }

    public virtual User User { get; set; } = null!;
    public virtual Role Role { get; set; } = null!;
}
