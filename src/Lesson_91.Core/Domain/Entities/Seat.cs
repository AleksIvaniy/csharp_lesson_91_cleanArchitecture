using Lesson_91.Core.Application.Abstractions;

namespace Lesson_91.Core.Domain.Entities;

public abstract class Seat
{
    public int Number { get; }

    protected internal Seat(int number)
    {
        if (number < 1)
            throw new ArgumentOutOfRangeException(nameof(number), number, "Номер места должен быть положительным");

        Number = number;
    }

    /// <summary>Забронировать место за указанным клиентом.</summary>
    public abstract BookedSeat Book(int clientId);

    /// <summary>Купить место для указанного посетителя.</summary>
    public abstract BoughtSeat Buy(int clientId);

    public abstract T Accept<T>(ISeatVisitor<T> visitor);
}
