namespace AMS.API.Features.Categories
{
    public static class DeleteCategory
    {
        public sealed record Command(Guid Id) : IRequest<Result<Deleted>>;

        public sealed class Validator : AbstractValidator<Command>
        {
            public Validator()
            {
                RuleFor(x => x.Id)
                    .NotEmpty()
                    .WithMessage("Category Id is required.");
            }
        }

        public class Handler(AppDbContext context, ILogger<Handler> logger, HybridCache cache) : IRequestHandler<Command, Result<Deleted>>
        {
            public async Task<Result<Deleted>> Handle(Command command, CancellationToken cancellationToken)
            {
                var category = await context.Categories
                    .Include(c => c.Models)
                    .SingleOrDefaultAsync(c => c.Id == command.Id, cancellationToken);

                if (category is null)
                {
                    logger.LogWarning("Category with id: {Id} not found.", command.Id);
                    return CategoryErrors.NotFound(command.Id);
                }

                bool categoryHasAssociatedModels = category.Models.Count > 0;
                if (categoryHasAssociatedModels)
                {
                    logger.LogWarning("Category with id: {Id} cannot be deleted because it has associated models.", command.Id);
                    return CategoryErrors.CategoryHasAssociatedModels;
                }

                context.Categories.Remove(category);
                await context.SaveChangesAsync(cancellationToken);
                await cache.RemoveByTagAsync(CategoryCacheOptions.Tags, cancellationToken);
                logger.LogInformation("Category with id: {Id} was deleted successfully.", command.Id);
                return Result.Deleted;
            }
        }
        public sealed class Endpoint : IEndpoint
        {
            public void MapEndpoint(IEndpointRouteBuilder app)
            {
                app.MapDelete("categories/{id:guid}", async (Guid id, ISender sender, CancellationToken ct = default) =>
                {
                    var command = new Command(id);
                    var result = await sender.Send(command, ct);

                    return result.Match(
                        _ => Results.NoContent(),
                        error => error.ToProblem());
                })
                .WithTags("Categories")
                .WithName("DeleteCategory")
                .WithSummary("Delete an existing category")
                .WithDescription("Deletes an existing category with the specified id.")
                .Produces<Deleted>(StatusCodes.Status204NoContent)
                .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
                .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
                .Produces<ProblemDetails>(StatusCodes.Status500InternalServerError);
            }
        }
    }
}
