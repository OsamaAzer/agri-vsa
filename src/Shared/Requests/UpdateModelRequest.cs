using FluentValidation;

namespace Shared.Requests
{
    public class UpdateModelRequest
    {
        public Guid Id { get; set; }
        public Guid CategoryId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int? AddedHours { get; set; }
    }

    public class UpdateModelRequestValidator : AbstractValidator<UpdateModelRequest>
    {
        public UpdateModelRequestValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Id is required.");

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
