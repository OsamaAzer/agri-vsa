namespace AMS.API.Features.Models;

public static class ModelMapper
{
    public static ModelDto ToDto(this Model model)
    {
        return new ModelDto
        {
            Id = model.Id,
            CategoryId = model.CategoryId,
            Name = model.Name,
            AddedHours = model.AddedHours,
        };
    }

    public static List<ModelDto> ToDtos(this List<Model> models)
    {
        return [.. models.Select(m => m.ToDto())];
    }
}
