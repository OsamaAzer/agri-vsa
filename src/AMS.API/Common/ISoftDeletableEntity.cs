namespace AMS.API.Common;

public interface ISoftDeletableEntity
{
    public string? DeletedBy { get; set; }
    public DateTimeOffset? DeletedAtUtc { get; set; }
    public bool IsDeleted { get; set; }

    public void Delete()
    {
        DeletedAtUtc = DateTimeOffset.UtcNow;
        IsDeleted = true;
    }
}
