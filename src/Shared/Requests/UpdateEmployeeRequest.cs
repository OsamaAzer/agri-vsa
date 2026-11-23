using FluentValidation;

using Shared.Contracts;

namespace Shared.Requests
{
    public class UpdateEmployeeRequest
    {
        public Guid Id { get; set; }
        public Guid LocationId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public PositionType Position { get; set; }
    }
    public sealed class UpdateEmployeeRequestValidator : AbstractValidator<UpdateEmployeeRequest>
    {
        public UpdateEmployeeRequestValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Id is required.");

            RuleFor(x => x.LocationId)
                .NotEmpty().WithMessage("LocationId is required.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(50).WithMessage("Name must not exceed 50 characters.");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("PhoneNumber is required.")
                .Matches(@"^(?:\0|0)(10|11|12|15)\d{8}$")
                .WithMessage("PhoneNumber must be a valid Egyptian phone number.");

            RuleFor(x => x.Position)
                .IsInEnum().WithMessage("Position must be a valid enum value.");
        }
    }
}