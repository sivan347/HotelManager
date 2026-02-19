using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Hotels.Create;

public class CreateHotelRequest
{
    public string Name { get; set; }
    public string Address { get; set; }
    public Country Country { get; set; }
    public City City { get; set; }
    public double Price { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}
