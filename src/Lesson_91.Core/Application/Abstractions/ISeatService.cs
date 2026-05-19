using Lesson_91.Core.Domain.Entities;

namespace Lesson_91.Core.Application.Abstractions;

public interface ISeatService
{
    Task<BookedSeat> BookSeatAsync(
        int sessionId,
        int place,
        int clientId,
        CancellationToken token = default);

    Task<BoughtSeat> BuySeatAsync(
        int sessionId,
        int place,
        int clientId,
        CancellationToken token = default);
}
