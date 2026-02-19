using Application.Abstractions.Utils.Extensions;

namespace Application.Hotels.Delete;

internal sealed class DeleteHotelCommandValidator : AbstractValidator<DeleteHotelCommand>
{
    public DeleteHotelCommandValidator()
    {
        RuleFor(c => c.HotelId).NotEmpty().WithError(HotelErrors.IsRequired("hotelId"));
    }
}
