using System.Runtime.CompilerServices;
using Application.Abstractions.Messaging;
using Application.Hotels.GetByGeoLocation;
using SharedKernel;
using Web.Api.Extensions;
using Web.Api.Infrastructure;

[assembly: InternalsVisibleTo("Web.ApiTests")]
namespace Web.Api.Endpoints.Hotels;

/// <summary>
/// Maps the endpoint for retrieving hotels based on geographical location.
/// </summary>
/// <remarks>This class provides an endpoint that allows clients to query for hotels within a specified radius of
/// given geographical coordinates. It is designed to be used in a web application context where hotel data is required
/// based on user location.</remarks>
internal sealed class GetByGeoLocation : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("hotels", GetHotelsByGeoLocationAsync)
        .WithTags(Tags.Hotels);
    }

    /// <summary>
    /// Retrieves a paginated list of hotels located within a specified radius of the given geographical coordinates.
    /// </summary>
    /// <param name="longitude">The longitude of the central point used to search for nearby hotels.</param>
    /// <param name="latitude">The latitude of the central point used to search for nearby hotels.</param>
    /// <param name="radiusKm">The search radius, in kilometers, from the specified coordinates. If null, a default value of 1 kilometer is
    /// used.</param>
    /// <param name="pageNumber">The page number to retrieve in the paginated results. If null, the first page is returned.</param>
    /// <param name="pageSize">The number of hotels to include per page in the paginated results. If null, a default value of 10 is used.</param>
    /// <param name="handler">An implementation of IQueryHandler that processes the query to retrieve hotels based on the specified criteria.</param>
    /// <param name="cancellationToken">A token that can be used to cancel the asynchronous operation.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains an IResult with a paginated response
    /// of hotels matching the search criteria, or an error result if the operation fails.</returns>
    public static async Task<IResult> GetHotelsByGeoLocationAsync
    (
        double longitude,
        double latitude,
        double? radiusKm,
        int? pageNumber,
        int? pageSize,
        IQueryHandler<GetHotelsByGeoLocationQuery, PagedResponse<GetHotelsByGeoLocationResponse>> handler,
        CancellationToken cancellationToken
    )
    {
        var query = new GetHotelsByGeoLocationQuery(longitude, latitude, radiusKm ?? 1, pageNumber ?? 1, pageSize ?? 10);
        Result<PagedResponse<GetHotelsByGeoLocationResponse>> result = await handler.Handle(query, cancellationToken);
        return result.Match(Results.Ok, CustomResults.Failure);
    }
}
