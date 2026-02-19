using Application.Abstractions.Messaging;
using SharedKernel;

namespace Application.Hotels.GetByGeoLocation;

public sealed record GetHotelsByGeoLocationQuery(double Longitude, double Latitude, double RadiusKm, int PageNumber, int PageSize) : IQuery<PagedResponse<GetHotelsByGeoLocationResponse>>;
