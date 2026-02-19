using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Microsoft.EntityFrameworkCore;

namespace Application.Hotels.Create;

internal sealed class CreateHotelCommandHandler(
    IApplicationDbContext context,
    IDateTimeProvider dateTimeProvider)
    : ICommandHandler<CreateHotelCommand, Guid>
{
    public async Task<Result<Guid>> Handle(CreateHotelCommand command, CancellationToken cancellationToken)
    {
        var hotel = new Hotel
        {
            Id = Guid.NewGuid(),
            Name = command.Request.Name,
            Address = command.Request.Address,
            Country = command.Request.Country,
            City = command.Request.City,
            CreatedAt = dateTimeProvider.UtcNow,
            Price = command.Request.Price,
            Latitude = command.Request.Latitude,
            Longitude = command.Request.Longitude
        };
        
        context.Hotels.Add(hotel);
        await context.SaveChangesAsync(cancellationToken);

        return hotel.Id;
    }
}
