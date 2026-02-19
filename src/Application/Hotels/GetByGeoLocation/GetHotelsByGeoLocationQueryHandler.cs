using System.Runtime.CompilerServices;
using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Application.Abstractions.Utils.Calculations;
using Application.Abstractions.Utils.Extensions;
using Microsoft.EntityFrameworkCore;

[assembly: InternalsVisibleTo("Web.ApiTests")]
namespace Application.Hotels.GetByGeoLocation;

/// <summary>
/// Handler for the GetHotelsByGeoLocationQuery. 
/// It retrieves hotels from the database that are within a specified radius of a given geographic location (latitude and longitude). 
/// The handler calculates the distance of each hotel from the requested location and returns a paginated list of hotels, ordered by price and distance.
/// </summary>
/// <param name="context"></param>
internal sealed class GetHotelsByGeoLocationQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetHotelsByGeoLocationQuery, PagedResponse<GetHotelsByGeoLocationResponse>>
{
    public async Task<Result<PagedResponse<GetHotelsByGeoLocationResponse>>> Handle(GetHotelsByGeoLocationQuery query, CancellationToken cancellationToken)
    {
        double lat = query.Latitude;
        double lon = query.Longitude;
        double km = query.RadiusKm;

        double latRange = km / 111;
        double lonRange = km / (111 * Math.Cos(lat * Math.PI / 180));

        List<Hotel> hotelsQuery = await context.Hotels
            .AsNoTracking()
            .Where(a =>
            a.Latitude >= lat - latRange &&
            a.Latitude <= lat + latRange &&
            a.Longitude >= lon - lonRange &&
            a.Longitude <= lon + lonRange)
            .ToListAsync(cancellationToken);

        PagedList<GetHotelsByGeoLocationResponse> results = hotelsQuery
            // For each hotel, return the name, the price, and the distance from requested location
            .Select(a => new GetHotelsByGeoLocationResponse
            {
                Id = a.Id,
                Name = a.Name,
                Price = a.Price,
                Distance = GeoCalculation.DistanceInKm(
                   lat, lon, a.Latitude, a.Longitude)
            })
            .Where(x => x.Distance <= query.RadiusKm)
            // The list should be ordered. Hotels that are cheaper and closer to requested location should be positioned closer to the top of the list.
            .OrderBy(x => x.Price)
                .ThenBy(x => x.Distance)
            .ToPagedListSafeAsync(query.PageNumber, query.PageSize, cancellationToken);

        return Result.Success(new PagedResponse<GetHotelsByGeoLocationResponse>
        {
            Items = [.. results],
            TotalCount = results.TotalCount,
            TotalPagesCount = results.TotalPagesCount
        });
    }
}
