namespace AMS.API.Features.Categories
{
    public static class GetCategoryById
    {
        public sealed record Query(Guid Id) : ICachedQuery<Result<CategoryDto>>
        {
            public string CacheKey => $"Category-{Id}";
            public string[] Tags => CategoryCacheOptions.Tags;
            public TimeSpan Expiration => CategoryCacheOptions.Expiration;
        }
        public sealed class Validator : AbstractValidator<Query>
        {
            public Validator()
            {
                RuleFor(x => x.Id)
                    .NotEmpty()
                    .WithMessage("Category Id is required.");
            }
        }
        public class Handler(AppDbContext context, ILogger<Handler> logger) : IRequestHandler<Query, Result<CategoryDto>>
        {
            public async Task<Result<CategoryDto>> Handle(Query command, CancellationToken cancellationToken)
            {
                CategoryDto? category = await context.Categories
                .Where(c => c.Id == command.Id)
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Type = c.Type,
                }).SingleOrDefaultAsync(cancellationToken);

                if (category is null)
                {
                    logger.LogWarning("Category with ID {CategoryId} not found.", command.Id);
                    return CategoryErrors.NotFound(command.Id);
                }

                logger.LogInformation("Category with ID {CategoryId} retrieved successfully.", command.Id);
                return category;
            }
        }
        public sealed class Endpoint : IEndpoint
        {
            public void MapEndpoint(IEndpointRouteBuilder app)
            {
                app.MapGet("categories/{id:guid}", async (Guid id, ISender sender, CancellationToken ct = default) =>
                {
                    var query = new Query(id);
                    var result = await sender.Send(query, ct);

                    return result.Match(
                        result => Results.Ok(result),
                        error => error.ToProblem());
                })
                .WithTags("Categories")
                .WithName("GetCategoryById")
                .WithSummary("Get a category by its ID")
                .WithDescription("Retrieves a category with the specified ID.")
                .Produces<CategoryDto>(StatusCodes.Status200OK)
                .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
                .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
                .Produces<ProblemDetails>(StatusCodes.Status500InternalServerError);
            }
        }
    }
}
