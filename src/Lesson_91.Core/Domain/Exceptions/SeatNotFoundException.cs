namespace Lesson_91.Core.Domain.Exceptions;

public sealed class SeatNotFoundException(int seat) : DomainException
{
    public int Seat { get; } = seat;

    public override string Message =>
        $"Место под номером {Seat} не найдено";
}
