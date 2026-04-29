using CCI.Domain.Enums;  // ← ADD THIS LINE

namespace CCI.Domain.Entities;

public abstract class BaseEntity
{
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
    public RecordStatus Status { get; set; } = RecordStatus.Active;
}
