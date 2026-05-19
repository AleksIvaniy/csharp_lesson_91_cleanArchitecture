using Lesson_91.Core.Application.Abstractions;
using Lesson_91.Core.Domain.Entities;

namespace Lesson_91.Core.Application.Services;

public sealed class SeatService(ISessionRepository sessionRepository) : ISeatService
{
    public async Task<BookedSeat> BookSeatAsync(
        int sessionId,
        int place,
        int clientId,
        CancellationToken token = default)
    {
        var session = await sessionRepository.GetSessionByIdAsync(sessionId, token);
        var bookedSeat = session.Book(place, clientId);
        await sessionRepository.UpdateSeatAsync(sessionId, bookedSeat, token);
        return bookedSeat;
    }

    public async Task<BoughtSeat> BuySeatAsync(
        int sessionId,
        int place,
        int clientId,
        CancellationToken token = default)
    {
        var session = await sessionRepository.GetSessionByIdAsync(sessionId, token);
        var boughtSeat = session.Buy(place, clientId);
        await sessionRepository.UpdateSeatAsync(sessionId, boughtSeat, token);
        return boughtSeat;
    }
}
