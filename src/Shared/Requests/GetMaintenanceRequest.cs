
using FluentValidation;

namespace Shared.Requests
{
    public sealed class GetMaintenanceRequest
    {
        public int Year { get; set; }
        public int Month { get; set; }
    }

    public class GetMaintenanceRequestValidator : AbstractValidator<GetMaintenanceRequest>
    {
        public GetMaintenanceRequestValidator()
        {
            RuleFor(m => m.Year).NotEmpty().WithMessage("Year is required.")
                .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.Now).Year).WithMessage("Year can't be in the future.");

            RuleFor(m => m.Month).NotEmpty().WithMessage("Month is required.")
                .InclusiveBetween(1,12).WithMessage("Month must be a valid value");
        }
    }
}
