namespace Lesson_91.Core.Domain.Exceptions;

public sealed class SessionNotFoundException(int sessionId) : DomainException
{
    public int SessionId { get; } = sessionId;

    public override string Message =>
        $"Сеанса {SessionId} не найдено";
}
