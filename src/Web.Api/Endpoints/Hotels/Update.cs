using Application.Abstractions.Messaging;
using Application.Hotels.Update;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Hotels;

internal sealed class Update : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("hotels/{id:guid}", async (
            Guid id,
            UpdateHotelRequest request,
            ICommandHandler<UpdateHotelCommand, Guid> handler,
            CancellationToken cancellationToken) =>
        {
            Result<Guid> result = await handler.Handle(new UpdateHotelCommand(id, request), cancellationToken);
            return result.Match(Results.Ok, CustomResults.Failure);
        })
        .WithTags(Tags.Hotels);
    }
}
