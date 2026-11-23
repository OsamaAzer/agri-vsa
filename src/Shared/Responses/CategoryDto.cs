using Shared.Contracts;

namespace Shared.Responses
{
    public class CategoryDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public CategoryType Type { get; set; }
        public List<ModelDto> Models { get; set; } = [];
        public int NumberOfModels { get; set; }
        public int NumberOfMachines { get; set; }
    }
}
