using FluentValidation;

using Shared.Contracts;

namespace Shared.Requests
{
    public class CreateCategoryRequest
    {
        public string Name { get; set; } = string.Empty;
        public CategoryType Type { get; set; }
    }

    public class CreateCategoryRequestValidator : AbstractValidator<CreateCategoryRequest>
    {
        public CreateCategoryRequestValidator()
        {
            RuleFor(x => x.Name)
               .NotEmpty().WithMessage("Name is required.")
               .MaximumLength(50).WithMessage("Name must not exceed 50 characters.");

            RuleFor(x => x.Type)
                .IsInEnum().WithMessage("Type must be a valid category type.");
        }

    }



}
