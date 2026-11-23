namespace AMS.API.Features.Models
{
    public sealed class GetModelById
    {
        public sealed record Query(Guid Id) : ICachedQuery<Result<ModelDto>>
        {
            public string CacheKey => $"Model_{Id}";
            public string[] Tags => ModelCacheOptions.Tags;
            public TimeSpan Expiration => ModelCacheOptions.Expiration;
        }
        public sealed class Validator : AbstractValidator<Query>
        {
            public Validator()
            {
                RuleFor(x => x.Id).NotEmpty().WithMessage("Id is required.");
            }
        }
        public sealed class Handler(AppDbContext context, ILogger<Handler> logger) : IRequestHandler<Query, Result<ModelDto>>
        {
            public async Task<Result<ModelDto>> Handle(Query query, CancellationToken cancellationToken)
            {
                ModelDto? model = await context.Models
                    .Where(m => m.Id == query.Id)
                    .Select(m => new ModelDto
                    {
                        Id = m.Id,
                        CategoryId = m.CategoryId,
                        Name = m.Name,
                        AddedHours = m.AddedHours,
                    })
                    .SingleOrDefaultAsync(cancellationToken);

                if (model is null)
                {
                    logger.LogWarning("Model with Id: {Id} does not exist", query.Id);
                    return ApplicationErrors.NotFound(nameof(model));
                }

                logger.LogInformation("Retrieving model with Id: {Id}", query.Id);
                return model;
            }
        }

        public sealed class Endpoint : IEndpoint
        {
            public void MapEndpoint(IEndpointRouteBuilder app)
            {
                app.MapGet("models/{id:guid}", async (Guid id, IMediator mediator) =>
                {
                    var result = await mediator.Send(new Query(id));

                    return result.Match(
                        model => Results.Ok(model),
                        error => error.ToProblem()
                    );
                })
                .WithTags("Models")
                .WithName("GetModelById")
                .WithSummary("Get a model by its ID.")
                .WithDescription("Retrieves a model by its unique identifier.")
                .Produces<ModelDto>(StatusCodes.Status200OK)
                .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
                .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
                .Produces<ProblemDetails>(StatusCodes.Status500InternalServerError);
            }
        }
    }
}
