using Shared.Contracts;

namespace Shared.Responses;

public sealed record MaintenanceDto
{
    public Guid Id { get; set; }
    public Guid MachineId { get; set; }
    public DateOnly Date { get; set; }
    public MaintenanceType Type { get; set; }
    public int? CurrentMachineHours { get; set; }
    public string? Description { get; set; }
    public List<EmployeeDto> Employees { get; set; } = [];
}
