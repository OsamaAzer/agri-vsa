namespace AMS.API.Common;

public class AuditableEntity : Entity
{
    public AuditableEntity() : base() { }
    public AuditableEntity(Guid id) : base(id) { }

    public DateTimeOffset? CreatedAtUtc { get; set; }
    public string? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAtUtc { get; set; }
    public string? UpdatedBy { get; set; }
}
