namespace Shared.Responses;

public sealed record LocationDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<EmployeeDto> Employees { get; set; } = [];
    public List<MachineDto> Machines { get; set; } = [];
    public int NumberOfEmployees { get; set; }
    public int NumberOfMachines { get; set; }
}
