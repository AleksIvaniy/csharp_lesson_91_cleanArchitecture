using Lesson_91.Core.Application.Abstractions;

namespace Lesson_91.Core.Domain.Entities;

public sealed class FreeSeat(int number) : Seat(number)
{
    public override BookedSeat Book(int clientId) => new(Number, clientId);

    public override BoughtSeat Buy(int clientId) => new(Number, clientId);

    public override T Accept<T>(ISeatVisitor<T> visitor) => visitor.Visit(this);
}
