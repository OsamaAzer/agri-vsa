using FluentValidation;

namespace Shared.Requests
{
    public class CreateModelRequest
    {
        public Guid CategoryId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int? AddedHours { get; set; }
    }

    public class CreateModelRequestValidator : AbstractValidator<CreateModelRequest>
    {
        public CreateModelRequestValidator()
        {
            RuleFor(x => x.CategoryId)
                .NotEmpty().WithMessage("CategoryId is required.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(50).WithMessage("Name must not exceed 50 characters.");

            RuleFor(x => x.AddedHours)
                .GreaterThan(0).WithMessage("AddedHours must be a non-negative value.")
                .When(x => x.AddedHours.HasValue);
        }
    }
}
