using FluentValidation;

using Shared.Contracts;

namespace Shared.Requests
{
    public class UpdateMaintenanceRequest
    {
        public Guid Id { get; set; }
        public Guid MachineId { get; set; }
        public DateOnly Date { get; set; }
        public MaintenanceType Type { get; set; }
        public int? CurrentMachineHours { get; set; }
        public string? Description { get; set; }
        public List<Guid> EmployeesId { get; set; } = [];
    }

    public class UpdateMaintenanceRequestValidator : AbstractValidator<UpdateMaintenanceRequest>
    {
        public UpdateMaintenanceRequestValidator()
        {
            RuleFor(m => m.Id)
                .NotEmpty()
                .WithMessage("Id is required.");

            RuleFor(m => m.MachineId)
                .NotEmpty()
                .WithMessage("Machine Id is required.");

            RuleFor(m => m.Date)
                .NotEmpty()
                .WithMessage("Date is required");

            RuleFor(m => m.Type)
                .IsInEnum()
                .WithMessage("Type must be valid.");

            RuleFor(m => m.CurrentMachineHours)
                .NotEmpty()
                .GreaterThan(0)
                .When(m => m.CurrentMachineHours.HasValue &&
                (m.Type == MaintenanceType.OilOnly || m.Type == MaintenanceType.OilWithFilters))
                .WithMessage("CurrentHours is required and must be a positive value.");

            RuleFor(m => m.Description)
                .NotEmpty()
                .WithMessage("Description is required.")
                .MaximumLength(500)
                .WithMessage("The maximum length of discription can't exceeds 500 character.");


            RuleFor(m => m.EmployeesId)
                .NotEmpty()
                .WithMessage("Employees are required.");
        }
    }
}
