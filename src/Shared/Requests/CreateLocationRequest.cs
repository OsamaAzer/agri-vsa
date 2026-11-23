using FluentValidation;

namespace Shared.Requests
{
    public class CreateLocationRequest
    {
        public string Name { get; set; } = string.Empty;
    }

    public class CreateLocationRequestValidator : AbstractValidator<CreateLocationRequest>
    {
        public CreateLocationRequestValidator()
        {
            RuleFor(x => x.Name)
               .NotEmpty().WithMessage("Name is required.")
               .MaximumLength(50).WithMessage("Name must not exceed 50 characters.");
        }

    }

}
