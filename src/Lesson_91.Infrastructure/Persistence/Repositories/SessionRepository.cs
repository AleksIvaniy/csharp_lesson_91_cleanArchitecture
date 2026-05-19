using Lesson_91.Core.Application.Abstractions;
using Lesson_91.Core.Domain.Entities;
using Lesson_91.Core.Domain.Exceptions;
using Lesson_91.Infrastructure.Persistence.Mapping;
using Microsoft.EntityFrameworkCore;

namespace Lesson_91.Infrastructure.Persistence.Repositories;

public sealed class SessionRepository(SessionDbContext context) : ISessionRepository
{
    public async Task<Session> GetSessionByIdAsync(int sessionId, CancellationToken token = default)
    {
        var found = await context.Sessions
            .AsNoTracking()
            .Include(s => s.Seats)
            .Where(s => s.Id == sessionId)
            .Select(x => new { x.Id, x.Seats })
            .FirstOrDefaultAsync(token);

        if (found is null)
            throw new SessionNotFoundException(sessionId);

        return new Session(found.Id, found.Seats.Select(seat => seat.ToDomainSeat()));
    }

    public async Task UpdateSeatAsync(int sessionId, Seat seat, CancellationToken token = default)
    {
        var databaseSeat = seat.Accept(new DatabaseSeatMapperSeatVisitor(sessionId));

        var updated = await context.Seats
            .Where(s => s.SessionId == sessionId && s.Number == seat.Number)
            .ExecuteUpdateAsync(
                calls => calls
                    .SetProperty(s => s.ClientId, databaseSeat.ClientId)
                    .SetProperty(s => s.Type, databaseSeat.Type),
                token);

        if (updated == 0)
            throw new SeatNotFoundException(seat.Number);
    }
}
