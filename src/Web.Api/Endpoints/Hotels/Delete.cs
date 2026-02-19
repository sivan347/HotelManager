using Application.Abstractions.Messaging;
using Application.Hotels.Delete;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Hotels;

internal sealed class Delete : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("hotels/{id:guid}", async (
            Guid id,
            ICommandHandler<DeleteHotelCommand> handler,
            CancellationToken cancellationToken) =>
        {
            var command = new DeleteHotelCommand(id);
            Result result = await handler.Handle(command, cancellationToken);
            return result.Match(Results.NoContent, CustomResults.Failure);
        })
        .WithTags(Tags.Hotels);
    }
}
