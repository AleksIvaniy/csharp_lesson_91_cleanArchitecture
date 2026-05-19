namespace Lesson_91.Core.Domain.Exceptions;

public sealed class SeatBoughtException(int clientId) : DomainException
{
    public int ClientId { get; } = clientId;

    public override string Message =>
        $"Указанное место уже куплено клиентом {ClientId}";
}
