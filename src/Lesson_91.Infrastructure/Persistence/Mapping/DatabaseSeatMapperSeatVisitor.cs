using Lesson_91.Core.Application.Abstractions;
using Lesson_91.Core.Domain.Entities;
using Lesson_91.Infrastructure.Persistence.Entities;

namespace Lesson_91.Infrastructure.Persistence.Mapping;

public sealed class DatabaseSeatMapperSeatVisitor(int sessionId) : ISeatVisitor<DatabaseSeat>
{
    public DatabaseSeat Visit(FreeSeat freeSeat) => new()
    {
        SessionId = sessionId,
        Type = SeatType.Free,
        Number = freeSeat.Number,
        ClientId = null,
    };

    public DatabaseSeat Visit(BookedSeat bookedSeat) => new()
    {
        SessionId = sessionId,
        Type = SeatType.Booked,
        Number = bookedSeat.Number,
        ClientId = bookedSeat.ClientId,
    };

    public DatabaseSeat Visit(BoughtSeat boughtSeat) => new()
    {
        SessionId = sessionId,
        Type = SeatType.Bought,
        Number = boughtSeat.Number,
        ClientId = boughtSeat.ClientId,
    };
}
