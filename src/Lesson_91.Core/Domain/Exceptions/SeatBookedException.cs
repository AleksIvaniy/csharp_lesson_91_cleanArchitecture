namespace Lesson_91.Core.Domain.Exceptions;

public sealed class SeatBookedException(int clientId) : DomainException
{
    public int ClientId { get; } = clientId;

    public override string Message =>
        $"Указанное место уже забронировано клиентом {ClientId}";
}
