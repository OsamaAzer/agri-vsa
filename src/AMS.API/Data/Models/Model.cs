namespace AMS.API.Data.Models;

public sealed class Model : AuditableEntity
{
    public Guid CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? AddedHours { get; set; }
    public Category? Category { get; set; }
}
