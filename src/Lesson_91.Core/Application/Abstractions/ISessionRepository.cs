using Lesson_91.Core.Domain.Entities;

namespace Lesson_91.Core.Application.Abstractions;

public interface ISessionRepository
{
    Task<Session> GetSessionByIdAsync(int sessionId, CancellationToken token = default);

    Task UpdateSeatAsync(int sessionId, Seat seat, CancellationToken token = default);
}
