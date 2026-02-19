namespace Application.Hotels.GetByGeoLocation;

public sealed class GetHotelsByGeoLocationResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public double Price { get; set; }
    public double Distance { get; set; }
}
