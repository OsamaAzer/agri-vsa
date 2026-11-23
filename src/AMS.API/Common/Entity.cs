namespace AMS.API.Common;

public class Entity : ISoftDeletableEntity
{
    public Guid Id { get; set; }

    public string? DeletedBy { get; set; }
    public DateTimeOffset? DeletedAtUtc { get; set; }
    public bool IsDeleted { get; set; }

    protected Entity() { }

    protected Entity(Guid id)
    {
        Id = id == Guid.Empty ? Guid.NewGuid() : id;
    }
}
