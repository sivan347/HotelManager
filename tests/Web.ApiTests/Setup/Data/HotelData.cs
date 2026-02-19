using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;

namespace Web.ApiTests.Setup.Data;

internal static class HotelData
{
    internal static List<Hotel> Hotels =>
    [
        new Hotel
        {
            Id = Guid.NewGuid(),
            Name = "Hotel A",
            Latitude = 10.0,
            Longitude = 20.0,
            Price = 100.0
        },
        new Hotel
        {
            Id = Guid.NewGuid(),
            Name = "Hotel B",
            Latitude = 10.5,
            Longitude = 20.5,
            Price = 150.0
        },
        new Hotel
        {
            Id = Guid.NewGuid(),
            Name = "Hotel C",
            Latitude = 11.0,
            Longitude = 21.0,
            Price = 80.0
        }
    ];
}
