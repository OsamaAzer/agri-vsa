using FluentValidation;

using Shared.Contracts;

namespace Shared.Requests
{
    public class UpdateCategoryRequest
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public CategoryType Type { get; set; }
    }

    public class UpdateCategoryRequestValidator : AbstractValidator<UpdateCategoryRequest>
    {
        public UpdateCategoryRequestValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Id is required.");

            RuleFor(x => x.Name)
               .NotEmpty().WithMessage("Name is required.")
               .MaximumLength(50).WithMessage("Name must not exceed 50 characters.");

            RuleFor(x => x.Type)
                .IsInEnum().WithMessage("Type must be a valid category type.");
        }

    }
}
