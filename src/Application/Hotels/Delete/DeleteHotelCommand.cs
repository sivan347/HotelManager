using Application.Abstractions.Messaging;

namespace Application.Hotels.Delete;

public sealed record DeleteHotelCommand(Guid HotelId) : ICommand;
