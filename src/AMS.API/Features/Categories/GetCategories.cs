namespace AMS.API.Features.Categories
{
    public static class GetCategories
    {
        public sealed record Query(CategoryType Type) : ICachedQuery<Result<List<CategoryDto>>>
        {
            public string CacheKey => Type == CategoryType.Main ?
                $"{nameof(CategoryType.Main)}_Categories" :
                $"{nameof(CategoryType.Attachment)}_Categories";
            public string[] Tags => CategoryCacheOptions.Tags;
            public TimeSpan Expiration => CategoryCacheOptions.Expiration;
        }

        public sealed class Validator : AbstractValidator<Query>
        {
            public Validator()
            {
                RuleFor(x => x.Type)
                    .IsInEnum()
                    .WithMessage("Invalid category type.");
            }
        }

        public class Handler(AppDbContext context, ILogger<Handler> logger) : IRequestHandler<Query, Result<List<CategoryDto>>>
        {
            public async Task<Result<List<CategoryDto>>> Handle(Query query, CancellationToken cancellationToken)
            {
                var categories = await context.Categories
                    .Where(c => c.Type == query.Type)
                    .OrderBy(c => c.Name)
                    .Select(c => new CategoryDto
                    {
                        Id = c.Id,
                        Name = c.Name,
                        Type = c.Type,
                        NumberOfModels = c.Models.Count,
                    })
                    .ToListAsync(cancellationToken);

                logger.LogInformation("Retrieved {Count} categories of type {Type}.", categories.Count, query.Type);
                return categories;
            }
        }
        public sealed class Endpoint : IEndpoint
        {
            public void MapEndpoint(IEndpointRouteBuilder app)
            {
                app.MapGet("categories", async ([FromQuery] CategoryType type, ISender sender, CancellationToken ct = default) =>
                {
                    var query = new Query(type);

                    var result = await sender.Send(query, ct);
                    return result.Match(
                        result => Results.Ok(result),
                        error => error.ToProblem());
                })
                .WithTags("Categories")
                .WithName("GetCategories")
                .WithSummary("Get categories by type")
                .WithDescription("Retrieves categories with the specified type.")
                .Produces<List<CategoryDto>>(StatusCodes.Status200OK)
                .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
                .Produces<ProblemDetails>(StatusCodes.Status500InternalServerError);
            }
        }
    }
}
