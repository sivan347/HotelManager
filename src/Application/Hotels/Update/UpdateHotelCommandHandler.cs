using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Microsoft.EntityFrameworkCore;

namespace Application.Hotels.Update;

internal sealed class UpdateHotelCommandHandler(
    IApplicationDbContext context)
    : ICommandHandler<UpdateHotelCommand, Guid>
{
    public async Task<Result<Guid>> Handle(UpdateHotelCommand command, CancellationToken cancellationToken)
    {
        Hotel? hotel = await context.Hotels
            .FirstOrDefaultAsync(t => t.Id == command.HotelId, cancellationToken);

        if (hotel is null)
        {
            return Result.Failure<Guid>(HotelErrors.NotFound(command.HotelId));
        }

        hotel.Name = command.Request.Name;
        hotel.Price = command.Request.Price;
        hotel.Address = command.Request.Address;
        hotel.Country = command.Request.Country;
        hotel.City = command.Request.City;
        hotel.Latitude = command.Request.Latitude;
        hotel.Longitude = command.Request.Longitude;

        await context.SaveChangesAsync(cancellationToken);
        return Result.Success(hotel.Id);
    }
}
