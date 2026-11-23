using Shared.Contracts;

namespace Shared.Responses;

public sealed record MachineDto
{
    public Guid Id { get; set; }
    public Guid ModelId { get; set; }
    public Guid LocationId { get; set; }
    public int LocalNumber { get; set; }
    public int? AddedHours { get; set; }
    public string? Name { get; set; }
    public string? SerialNumber { get; set; }
    public int? CurrentHours { get; set; }
    public int? NextService { get; set; }
    public int? RemainingHours { get; set; }
    public bool IsMainMachine { get; set; }
    public Status Status { get; set; }
    public string? DescriptionOfMalfunction { get; set; }
    public string? LocationName { get; set; }
    public ModelDto? Model { get; set; }
    public List<MaintenanceDto> Maintenances { get; set; } = [];
}
