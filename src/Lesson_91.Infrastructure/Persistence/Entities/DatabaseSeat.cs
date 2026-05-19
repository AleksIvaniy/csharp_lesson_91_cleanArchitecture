using Lesson_91.Core.Domain.Entities;

namespace Lesson_91.Infrastructure.Persistence.Entities;

public class DatabaseSeat
{
    public int SessionId { get; set; }

    public DatabaseSession? Session { get; set; }

    public int Number { get; set; }

    public SeatType Type { get; set; }

    public int? ClientId { get; set; }

    public Seat ToDomainSeat()
    {
        return Type switch
        {
            SeatType.Free => new FreeSeat(Number),
            SeatType.Booked when ClientId is null => throw new InvalidOperationException(
                $"Место для сеанса {SessionId} под номером {Number} помечено забронированным, но Id клиента отсутствует"),
            SeatType.Booked => new BookedSeat(Number, ClientId!.Value),
            SeatType.Bought when ClientId is null => throw new InvalidOperationException(
                $"Место для сеанса {SessionId} под номером {Number} помечено купленным, но Id клиента отсутствует"),
            SeatType.Bought => new BoughtSeat(Number, ClientId!.Value),
            _ => throw new ArgumentOutOfRangeException(nameof(Type), Type, "Неизвестный тип места"),
        };
    }
}
