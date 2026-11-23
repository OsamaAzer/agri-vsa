namespace AMS.API.Features.Models;

public static class ModelErrors
{
    public static Error IdRequired => Error.Validation("Model.Id.Required", "Id is required.");

    public static Error CategoryIdRequired => Error.Validation("Model.CategoryId.Required", "Category ID is required.");

    public static Error NameAlreadyExists => Error.Validation("Model.Name.AlreadyExists", "Model with that name already exists.");

    public static Error NameRequired => Error.Validation("Model.Name.Required", "Name is required.");

    public static Error AddedHoursRequired => Error.Validation("Model.AddedHours.Required", "Added hours is required.");

    public static Error InvalidAddedHours => Error.Validation("Model.AddedHours.Invalid", "Added hours must be a positive integer.");

    public static Error ModelHasAssociatedMachines => Error.Validation("Model.HasAssociatedMachines", "Model cannot be deleted because it has associated machines.");
}
