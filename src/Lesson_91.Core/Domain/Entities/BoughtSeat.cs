using Lesson_91.Core.Application.Abstractions;
using Lesson_91.Core.Domain.Exceptions;

namespace Lesson_91.Core.Domain.Entities;

public sealed class BoughtSeat(int number, int clientId) : Seat(number)
{
    public int ClientId { get; } = clientId;

    public override BookedSeat Book(int clientId) =>
        throw new SeatBoughtException(ClientId);

    public override BoughtSeat Buy(int clientId)
    {
        if (ClientId == clientId)
            return this;

        throw new SeatBoughtException(ClientId);
    }

    public override T Accept<T>(ISeatVisitor<T> visitor) => visitor.Visit(this);
}
