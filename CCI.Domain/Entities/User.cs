using System.ComponentModel.DataAnnotations;

namespace CCI.Domain.Entities;

public class User : BaseEntity
{
    [Key]
    public long Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string UserEmail { get; set; } = string.Empty;
    public string? ProfilePhoto { get; set; }
    public string PasswordHash { get; set; } = string.Empty;
    public bool IsSuperAdmin { get; set; } = false;
    public bool IsAccountLocked { get; set; } = false;
    public string? VerificationToken { get; set; }
    public DateTime? VerifiedAt { get; set; }
    public int LoginAttempts { get; set; } = 0;
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiryTime { get; set; }
    public DateTime? LastLoginAt { get; set; }

    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}
