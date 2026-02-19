using Application.Abstractions.Data;
using Application.Hotels.GetByGeoLocation;
using Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Web.Api.Endpoints.Hotels;
using Web.ApiTests.Setup.Data;

namespace Web.ApiTests.Endpoints.Hotels;

public class HotelEnpointsTest
{
    /// <summary>
    /// Asynchronously tests that the GetHotelsByGeoLocationAsync method returns a non-null result when provided with
    /// valid geographical parameters.
    /// </summary>
    /// <remarks>This test verifies that the GetHotelsByGeoLocationAsync method successfully returns a result
    /// object when called with valid longitude, latitude, radius, page number, and page size values. The test does not
    /// assert the contents of the result, only that it is not null.</remarks>
    /// <returns>A task that represents the asynchronous test operation.</returns>
    [Fact]
    public async Task GetByGeoLocation_ReturnsOkAync()
    {
        // Arrange
        double longitude = 10.0;
        double latitude = 20.0;
        double? radiusKm = 10.0;
        int? pageNumber = 1;
        int? pageSize = 10;
        DbSet<Hotel> data = HotelData.Hotels.BuildMockDbSet<Hotel>();
        IApplicationDbContext appContext = Substitute.For<IApplicationDbContext>();
        appContext.Hotels.Returns(data);
        var handler = new GetHotelsByGeoLocationQueryHandler(appContext);

        // Act
        IResult result = await GetByGeoLocation.GetHotelsByGeoLocationAsync(
            longitude,
            latitude,
            radiusKm,
            pageNumber,
            pageSize,
            handler,
            default);

        // Assert
        Assert.NotNull(result);
    }
}
