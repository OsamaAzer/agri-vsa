using AMS.API.Features.Categories;
using AMS.API.Features.Models;

namespace AMS.API.Features.Categories;

public static class CategoryMapper
{
    public static CategoryDto ToDto(this Category category)
    {
        return new CategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            Type = category.Type,
            Models = category.Models?.Select(m => m.ToDto()).ToList() ?? [],
        };
    }

    public static List<CategoryDto> ToDtos(this List<Category> categories)
    {
        return [.. categories.Select(c => c.ToDto())];
    }
}
