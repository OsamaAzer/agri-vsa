using FluentValidation;

using Shared.Contracts;

namespace Shared.Requests
{
    public class UpdateMachineRequest
    {
        public Guid Id { get; set; }
        public Guid ModelId { get; set; }
        public Guid LocationId { get; set; }
        public int LocalNumber { get; set; }
        public string SerialNumber { get; set; } = string.Empty;
        public int? CurrentHours { get; set; }
        public int? NextService { get; set; }
        public bool IsMainMachine { get; set; }
        public Status Status { get; set; }
        public string? DescriptionOfMalfunction { get; set; }
    }

    public sealed class UpdateMachineRequestValidator : AbstractValidator<UpdateMachineRequest>
    {
        public UpdateMachineRequestValidator()
        {
            RuleFor(m => m.Id).NotEmpty()
            .WithMessage("Id is required.");

            RuleFor(m => m.ModelId).NotEmpty()
            .WithMessage("ModelId is required.");

            RuleFor(m => m.LocationId).NotEmpty()
            .WithMessage("LocationId is required.");

            RuleFor(m => m.LocalNumber).NotEmpty()
                .WithMessage("LocalNumber is required.")
                .GreaterThan(0).WithMessage("Local Number must be greater then zero");

            RuleFor(m => m.SerialNumber).NotEmpty()
                .WithMessage("SerialNumber is required.");

            RuleFor(m => m.CurrentHours)
                .GreaterThan(0).When(m => m.CurrentHours.HasValue)
                .WithMessage("Current hours is required for main Machines.");

            RuleFor(m => m.NextService)
                .GreaterThanOrEqualTo(m => m.CurrentHours)
                .When(m => m.NextService.HasValue && m.CurrentHours.HasValue)
                .WithMessage("Next service hours is required for main Machines and must be greater than Current hours.");

            RuleFor(m => m.Status).IsInEnum()
                .WithMessage("Status is required and must be a valid enum value.");

            RuleFor(m => m.DescriptionOfMalfunction).NotEmpty()
                .When(m => m.Status == Status.UnderMaintenance)
                .WithMessage("Description is required for under maintenence Machines.");
        }
    }
}
