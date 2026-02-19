using Application.Abstractions.Utils.Extensions;

namespace Application.Hotels.Create;

public class CreateHandlerCommandValidator : AbstractValidator<CreateHotelCommand>
{
    public CreateHandlerCommandValidator()
    {
        RuleFor(c => c.Request).NotNull().WithError(HotelErrors.IsRequired("request"));
        RuleFor(c => c.Request.Name).NotEmpty().WithError(HotelErrors.IsRequired("name"));
        RuleFor(c => c.Request.Country).IsInEnum().WithError(HotelErrors.IsRequired("country"));
        RuleFor(c => c.Request.City).IsInEnum().WithError(HotelErrors.IsRequired("city"));
        RuleFor(c => c.Request.Address).NotEmpty().WithError(HotelErrors.IsRequired("address"));
        RuleFor(c => c.Request.Latitude).NotEmpty().WithError(HotelErrors.IsRequired("latitude"));
        RuleFor(c => c.Request.Longitude).NotEmpty().WithError(HotelErrors.IsRequired("longitude"));
    }
}
