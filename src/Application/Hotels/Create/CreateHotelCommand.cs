using Application.Abstractions.Messaging;

namespace Application.Hotels.Create;

public sealed record CreateHotelCommand(CreateHotelRequest Request) : ICommand<Guid>;
