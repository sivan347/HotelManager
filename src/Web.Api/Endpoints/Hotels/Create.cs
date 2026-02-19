using Application.Abstractions.Messaging;
using Application.Hotels.Create;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Hotels;

internal sealed class Create : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("hotels", async (
            CreateHotelRequest request,
            ICommandHandler<CreateHotelCommand, Guid> handler,
            CancellationToken cancellationToken) =>
        {
            Result<Guid> result = await handler.Handle(new CreateHotelCommand(request), cancellationToken);
            return result.Match(Results.Ok, CustomResults.Failure);
        })
        .WithTags(Tags.Hotels);
    }
}
