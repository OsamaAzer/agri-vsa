namespace AMS.API.Features.Models
{
    public static class DeleteModel
    {
        public sealed record Command(Guid Id) : IRequest<Result<Deleted>>;

        public sealed class Validator : AbstractValidator<Command>
        {
            public Validator()
            {
                RuleFor(x => x.Id).NotEmpty().WithMessage("Id is required.");
            }
        }
        public sealed class Handler(AppDbContext context, ILogger<Handler> logger, HybridCache cache) : IRequestHandler<Command, Result<Deleted>>
        {
            public async Task<Result<Deleted>> Handle(Command command, CancellationToken cancellationToken)
            {
                var model = await context.Models
                    .SingleOrDefaultAsync(m => m.Id == command.Id, cancellationToken);

                if (model is null)
                {
                    logger.LogWarning("Model with Id: {Id} does not exist", command.Id);
                    return ApplicationErrors.NotFound(nameof(Model));
                }

                // var modelHasAssociatedMachines = model.Machines.Count > 0;

                // if (modelHasAssociatedMachines)
                // {
                //     logger.LogWarning("Model with Id: {Id} cannot be deleted because it has associated machines.", command.Id);
                //     return ModelErrors.ModelHasAssociatedMachines;
                // }

                context.Models.Remove(model);
                await context.SaveChangesAsync(cancellationToken);
                await cache.RemoveByTagAsync(ModelCacheOptions.Tags, cancellationToken);
                logger.LogInformation("Model with Id: {Id} was deleted successfully.", command.Id);
                return Result.Deleted;
            }
        }
        public sealed class Endpoint : IEndpoint
        {
            public void MapEndpoint(IEndpointRouteBuilder app)
            {
                app.MapDelete("models/{id:guid}", async (Guid id, ISender sender, CancellationToken ct = default) =>
                {
                    var result = await sender.Send(new Command(id), ct);

                    return result.Match(
                        model => Results.NoContent(),
                        error => error.ToProblem()
                    );
                })
                .WithTags("Models")
                .WithName("DeleteModel")
                .WithSummary("Delete an existing model.")
                .WithDescription("Deletes an existing model from the system.")
                .Produces<Deleted>(StatusCodes.Status204NoContent)
                .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
                .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
                .Produces<ProblemDetails>(StatusCodes.Status500InternalServerError);
            }
        }
    }
}
