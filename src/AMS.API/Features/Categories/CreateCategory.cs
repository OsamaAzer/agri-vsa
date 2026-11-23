namespace AMS.API.Features.Categories;

public static class CreateCategory
{
    public sealed record Command(string Name, CategoryType Type) : IRequest<Result<CategoryDto>>;

    public sealed class Validator : AbstractValidator<Command>
    {
        public Validator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Category name is required.");

            RuleFor(x => x.Type)
                .IsInEnum().WithMessage("Invalid category type.");
        }
    }

    public class Handler(AppDbContext context, ILogger<Handler> logger, HybridCache cache) : IRequestHandler<Command, Result<CategoryDto>>
    {
        public async Task<Result<CategoryDto>> Handle(Command command, CancellationToken cancellationToken)
        {
            bool categoryExists = await context.Categories
                .AnyAsync(c => EF.Functions.Like(c.Name, command.Name), cancellationToken);

            if (categoryExists)
            {
                logger.LogWarning("Category with name {Name} already exists", command.Name);

                return CategoryErrors.NameAlreadyExists;
            }

            var category = new Category
            {
                Id = Guid.NewGuid(),
                Name = command.Name,
                Type = command.Type
            };

            context.Categories.Add(category);
            await context.SaveChangesAsync(cancellationToken);
            await cache.RemoveByTagAsync(CategoryCacheOptions.Tags, cancellationToken);
            logger.LogInformation("Category with ID {Id} created successfully", category.Id);
            return category.ToDto();
        }
    }

    public sealed record CreateCategoryRequest(string Name, CategoryType Type);
    public sealed class Endpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("categories", async (CreateCategoryRequest request, ISender sender, CancellationToken ct = default) =>
            {
                var command = new Command(request.Name, request.Type);
                var result = await sender.Send(command, ct);

                return result.Match(
                    category => Results.CreatedAtRoute($"categories/{category.Id}", category),
                    errors => errors.ToProblem());
            })
            .WithTags("Categories")
            .WithName("CreateCategory")
            .WithSummary("Create a new category")
            .WithDescription("Creates a new category with the specified name and type.")
            .Produces<CategoryDto>(StatusCodes.Status201Created)
            .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
            .Produces<ProblemDetails>(StatusCodes.Status500InternalServerError);
        }
    }
}

