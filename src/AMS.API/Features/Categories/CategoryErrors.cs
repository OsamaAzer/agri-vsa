namespace AMS.API.Features.Categories;

public static class CategoryErrors
{
    public static Error NameAlreadyExists => Error.Validation("Category.Name.AlreadyExists", "Category with that name already exists.");

    public static Error NotFound(Guid id) => Error.NotFound("Category.NotFound", $"Category with ID '{id}' not found.");

    public static Error CategoryHasAssociatedModels => Error.Validation("Category.HasAssociatedModels", "Category cannot be updated or deleted because it has associated models.");
}
