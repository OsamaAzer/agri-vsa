namespace AMS.API.Features.Models
{
    public static class UpdateModel
    {
        public sealed record Command(Guid Id, string Name, int? AddedHours) : IRequest<Result<Updated>>;

        public sealed class Validator : AbstractValidator<Command>
        {
            public Validator()
            {
                RuleFor(x => x.Id).NotEmpty().WithMessage("Id is required.");
                RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required.");
                RuleFor(x => x.AddedHours).GreaterThan(0).WithMessage("AddedHours must be a positive value.").When(x => x.AddedHours.HasValue);
            }
        }
        public sealed class Handler(AppDbContext context, ILogger<Handler> logger, HybridCache cache) : IRequestHandler<Command, Result<Updated>>
        {
            public async Task<Result<Updated>> Handle(Command command, CancellationToken cancellationToken)
            {
                var model = await context.Models.FindAsync([command.Id], cancellationToken);

                if (model is null)
                {
                    logger.LogWarning("Model with id: {Id} not found.", command.Id);

                    return ApplicationErrors.NotFound(nameof(Model));
                }

                Category? category = await context.Categories
                    .FindAsync([model.CategoryId], cancellationToken);

                if (category is null)
                {
                    logger.LogWarning("Category with id {Id} does not exist.", model.CategoryId);

                    return ApplicationErrors.NotFound(nameof(category));
                }

                var modelExists = await context.Models
                    .AnyAsync(m => EF.Functions.Like(m.Name, command.Name) && m.Id != model.Id, cancellationToken);

                if (modelExists)
                {
                    logger.LogWarning("Model with name: {Name} already exists.", command.Name);

                    return ModelErrors.NameAlreadyExists;
                }

                model.Name = command.Name;
                model.AddedHours = command.AddedHours;

                await context.SaveChangesAsync(cancellationToken);
                await cache.RemoveByTagAsync(ModelCacheOptions.Tags, cancellationToken);
                logger.LogInformation("Model with id: {Id} was updated successfully.", command.Id);
                return Result.Updated;
            }
        }

        public sealed class Endpoint : IEndpoint
        {
            public void MapEndpoint(IEndpointRouteBuilder app)
            {
                app.MapPut("models/{id:guid}", async (Guid id, Command command, ISender sender, CancellationToken ct = default) =>
                {
                    var result = await sender.Send(command, ct);

                    return result.Match(
                        model => Results.NoContent(),
                        error => error.ToProblem()
                    );
                })
                .WithTags("Models")
                .WithName("UpdateModel")
                .WithSummary("Update an existing model.")
                .WithDescription("Updates an existing model in the system with the specified name and added hours.")
                .Produces<Updated>(StatusCodes.Status204NoContent)
                .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
                .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
                .Produces<ProblemDetails>(StatusCodes.Status500InternalServerError);
            }
        }
    }
}
