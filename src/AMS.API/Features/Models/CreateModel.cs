namespace AMS.API.Features.Models
{
    public sealed class CreateModel
    {
        public sealed record Command(Guid CategoryId, string Name, int? AddedHours) : IRequest<Result<ModelDto>>;

        public sealed class Validator : AbstractValidator<Command>
        {
            public Validator()
            {
                RuleFor(x => x.CategoryId).NotEmpty().WithMessage("CategoryId is required.");
                RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required.");
                RuleFor(x => x.AddedHours).GreaterThan(0).WithMessage("AddedHours must be a positive value.").When(x => x.AddedHours.HasValue);
            }
        }
        public sealed class Handler(AppDbContext context, ILogger<Handler> logger, HybridCache cache) : IRequestHandler<Command, Result<ModelDto>>
        {
            public async Task<Result<ModelDto>> Handle(Command command, CancellationToken cancellationToken)
            {
                Category? category = await context.Categories
                    .FindAsync([command.CategoryId], cancellationToken);

                if (category is null)
                {
                    logger.LogWarning("Category with id {Id} does not exist.", command.CategoryId);
                    return ApplicationErrors.NotFound(nameof(category));
                }

                var modelExists = await context.Models
                    .AnyAsync(m => EF.Functions.Like(m.Name, command.Name), cancellationToken);

                if (modelExists)
                {
                    logger.LogWarning("Model with name: {Name} already exists.", command.Name);
                    return ModelErrors.NameAlreadyExists;
                }

                var model = new Model
                {
                    Id = Guid.NewGuid(),
                    Name = command.Name,
                    AddedHours = command.AddedHours
                };

                context.Models.Add(model);
                await context.SaveChangesAsync(cancellationToken);
                await cache.RemoveByTagAsync(ModelCacheOptions.Tags, cancellationToken);
                logger.LogInformation("Model created with Id: {Id}", model.Id);
                return model.ToDto();
            }
        }

        public sealed class Endpoint : IEndpoint
        {
            public void MapEndpoint(IEndpointRouteBuilder app)
            {
                app.MapPost("models", async (Command command, IMediator mediator) =>
                {
                    var result = await mediator.Send(command);

                    return result.Match(
                        model => Results.Created($"models/{model.Id}", model),
                        error => error.ToProblem()
                    );
                })
                .WithTags("Models")
                .WithName("CreateModel")
                .WithSummary("Create a new model.")
                .WithDescription("Creates a new model with the specified name and added hours.")
                .Produces<ModelDto>(StatusCodes.Status201Created)
                .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
                .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
                .Produces<ProblemDetails>(StatusCodes.Status500InternalServerError);
            }
        }
    }
}