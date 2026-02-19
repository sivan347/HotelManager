using SharedKernel;

namespace Domain.Entities;

public sealed class Hotel : Entity
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public double Price { get; set; }
    public string Address { get; set; } = null!;
    public Country Country { get; set; }
    public City City { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid CreatedBy { get; set; }
}
