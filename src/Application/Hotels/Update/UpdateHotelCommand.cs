using Application.Abstractions.Messaging;

namespace Application.Hotels.Update;

public sealed record UpdateHotelCommand(Guid HotelId, UpdateHotelRequest Request) : ICommand<Guid>;
