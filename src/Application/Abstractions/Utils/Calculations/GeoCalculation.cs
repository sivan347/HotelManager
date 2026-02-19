namespace Application.Abstractions.Utils.Calculations;

public static class GeoCalculation
{
    /// <summary>
    /// Calculates the great-circle distance, in kilometers, between two geographic coordinates specified by latitude
    /// and longitude.
    /// </summary>
    /// <remarks>This method uses the Haversine formula to compute the shortest distance over the Earth's
    /// surface, assuming a spherical Earth with a radius of 6,371 kilometers. The result may be affected by the Earth's
    /// actual shape and local terrain.</remarks>
    /// <param name="lat1">The latitude of the first point, in degrees. Valid values are between -90 and 90.</param>
    /// <param name="lon1">The longitude of the first point, in degrees. Valid values are between -180 and 180.</param>
    /// <param name="lat2">The latitude of the second point, in degrees. Valid values are between -90 and 90.</param>
    /// <param name="lon2">The longitude of the second point, in degrees. Valid values are between -180 and 180.</param>
    /// <returns>The distance, in kilometers, between the two specified points along the surface of the Earth.</returns>
    public static double DistanceInKm(
        double lat1, double lon1,
        double lat2, double lon2)
    {
        const double R = 6371; // Earth radius km
        double dLat = DegreesToRadians(lat2 - lat1);
        double dLon = DegreesToRadians(lon2 - lon1);

        double a =
            Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
            Math.Cos(DegreesToRadians(lat1)) *
            Math.Cos(DegreesToRadians(lat2)) *
            Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

        double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return R * c;
    }

    private static double DegreesToRadians(double deg)
        => deg * Math.PI / 180;
}
