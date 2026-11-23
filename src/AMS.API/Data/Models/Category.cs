namespace AMS.API.Data.Models;

public sealed class Category : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public CategoryType Type { get; set; }
    public ICollection<Model> Models { get; set; } = [];
}