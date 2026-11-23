using Shared.Contracts;

namespace Shared.Responses;

public sealed record ModelDto
{
    public Guid Id { get; set; }
    public Guid CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public CategoryType CategoryType { get; set; }
    public int? AddedHours { get; set; }
    public List<MachineDto> Machines { get; set; } = [];
    public int NumberOfMachines { get; set; }
}