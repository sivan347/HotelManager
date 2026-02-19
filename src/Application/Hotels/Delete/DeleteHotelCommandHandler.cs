using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Microsoft.EntityFrameworkCore;

namespace Application.Hotels.Delete;

internal sealed class DeleteHotelCommandHandler(IApplicationDbContext context)
    : ICommandHandler<DeleteHotelCommand>
{
    public async Task<Result> Handle(DeleteHotelCommand command, CancellationToken cancellationToken)
    {
        Hotel? hotel = await context.Hotels
            .SingleOrDefaultAsync(t => t.Id == command.HotelId, cancellationToken);

        if (hotel is null)
        {
            return Result.Failure(HotelErrors.NotFound(command.HotelId));
        }

        context.Hotels.Remove(hotel);
        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
