namespace AMS.API.Features.Categories
{
    public static class GetCategoryModels
    {
        public sealed record Query(Guid Id) : ICachedQuery<Result<List<ModelDto>>>
        {
            public string CacheKey => $"Category-{Id}-Models";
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

        public sealed class Handler(AppDbContext context, ILogger<Handler> logger) : IRequestHandler<Query, Result<List<ModelDto>>>
        {
            public async Task<Result<List<ModelDto>>> Handle(Query query, CancellationToken ct)
            {
                bool categoryExists = await context.Categories.AnyAsync(c => c.Id == query.Id, ct);

                if (!categoryExists)
                {
                    logger.LogWarning("Category with id {Id} doesn't exist.", query.Id);
                    return ApplicationErrors.NotFound(nameof(Category));
                }

                List<ModelDto> models = await context.Models
                        .Where(m => m.CategoryId == query.Id)
                        .OrderBy(m => m.Name)
                        .Select(m => new ModelDto
                        {
                            Id = m.Id,
                            CategoryId = m.CategoryId,
                            Name = m.Name,
                            AddedHours = m.AddedHours
                        })
                        .ToListAsync(ct) ?? [];


                logger.LogInformation("Retreiving category models with modelId: {Id}.", query.Id);

                return models;
            }
        }

        public sealed class Endpoint : IEndpoint
        {
            public void MapEndpoint(IEndpointRouteBuilder endpoints)
            {
                endpoints.MapGet("categories/{categoryId:guid}/models", async (Guid categoryId, IMediator mediator, CancellationToken ct = default) =>
                {
                    var query = new Query(categoryId);
                    Result<List<ModelDto>> result = await mediator.Send(query, ct);

                    return result.Match(
                        data => Results.Ok(data),
                        errors => errors.ToProblem());
                })
                .WithTags("Categories")
                .WithName("GetCategoryModels")
                .WithSummary("Get models for a category")
                .WithDescription("Retrieves all models for the specified category.")
                .Produces<List<ModelDto>>(StatusCodes.Status200OK)
                .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
                .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
                .Produces<ProblemDetails>(StatusCodes.Status500InternalServerError);
            }
        }
    }
}
