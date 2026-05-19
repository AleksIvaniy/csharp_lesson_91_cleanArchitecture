using Lesson_91.Core.Application.Abstractions;
using Lesson_91.Core.Domain.Exceptions;

namespace Lesson_91.Core.Domain.Entities;

public sealed class BookedSeat(int number, int clientId) : Seat(number)
{
    public int ClientId { get; } = clientId;

    public override BookedSeat Book(int clientId)
    {
        if (ClientId == clientId)
            return this;

        throw new SeatBookedException(ClientId);
    }

    public override BoughtSeat Buy(int clientId)
    {
        if (ClientId == clientId)
            return new BoughtSeat(Number, clientId);

        throw new SeatBookedException(ClientId);
    }

    public override T Accept<T>(ISeatVisitor<T> visitor) => visitor.Visit(this);
}
