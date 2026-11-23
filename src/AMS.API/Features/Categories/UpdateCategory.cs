namespace AMS.API.Features.Categories
{
    public static class UpdateCategory
    {
        public sealed record Command(Guid Id, string Name, CategoryType Type) : IRequest<Result<Updated>>;

        public sealed class Validator : AbstractValidator<Command>
        {
            public Validator()
            {
                RuleFor(x => x.Id).NotEmpty().WithMessage("Category Id is required.");
                RuleFor(x => x.Name).NotEmpty().WithMessage("Category Name is required.")
                    .MaximumLength(50).WithMessage("Category must not exceed 50 characters.");
                RuleFor(x => x.Type).IsInEnum().WithMessage("Category Type is required.");
            }
        }

        public class Handler(AppDbContext context, ILogger<Handler> logger, HybridCache cache) : IRequestHandler<Command, Result<Updated>>
        {
            public async Task<Result<Updated>> Handle(Command command, CancellationToken cancellationToken)
            {
                var category = await context.Categories
                    .FindAsync([command.Id], cancellationToken);

                if (category is null)
                {
                    logger.LogWarning("Category with id: {Id} not found.", command.Id);
                    return ApplicationErrors.NotFound(nameof(Category));
                }

                bool newNameExists = await context.Categories
                    .AnyAsync(c => c.Id != command.Id && EF.Functions.Like(c.Name, command.Name), cancellationToken);

                if (newNameExists)
                {
                    logger.LogWarning("Category with name: {Name} already exists.", command.Name);
                    return CategoryErrors.NameAlreadyExists;
                }

                bool categoryHasModels = await context.Models
                    .AnyAsync(m => m.CategoryId == command.Id, cancellationToken);

                if (categoryHasModels && category.Type != command.Type)
                {
                    logger.LogWarning("Category with id: {Id} has models and cannot change type.", command.Id);
                    return CategoryErrors.CategoryHasAssociatedModels;
                }

                category.Name = command.Name;
                category.Type = command.Type;

                context.Update(category);
                await context.SaveChangesAsync(cancellationToken);
                await cache.RemoveByTagAsync(CategoryCacheOptions.Tags, cancellationToken);
                logger.LogInformation("Category with id: {Id} was updated successfully.", command.Id);
                return Result.Updated;
            }
        }
        public sealed record UpdateCategoryRequest(Guid Id, string Name, CategoryType Type);
        public sealed class Endpoint : IEndpoint
        {
            public void MapEndpoint(IEndpointRouteBuilder app)
            {
                app.MapPut("categories/{id:guid}", async (Guid id, [FromBody] UpdateCategoryRequest request, ISender sender, CancellationToken ct = default) =>
                {
                    var command = new Command(request.Id, request.Name, request.Type);

                    var result = await sender.Send(command, ct);
                    return result.Match(
                        _ => Results.NoContent(),
                        error => error.ToProblem());
                })
                .WithTags("Categories")
                .WithName("UpdateCategory")
                .WithSummary("Update an existing category")
                .WithDescription("Updates an existing category with the specified name and type.")
                .Produces(StatusCodes.Status204NoContent)
                .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
                .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
                .Produces<ProblemDetails>(StatusCodes.Status500InternalServerError);
            }
        }
    }
}
