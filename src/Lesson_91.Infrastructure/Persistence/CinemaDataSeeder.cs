using Lesson_91.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace Lesson_91.Infrastructure.Persistence;

public static class CinemaDataSeeder
{
    public static async Task SeedAsync(SessionDbContext context, CancellationToken token = default)
    {
        if (await context.Sessions.AnyAsync(token))
            return;

        var session = new DatabaseSession
        {
            MovieId = 1,
            Start = DateTime.UtcNow.AddHours(2),
            End = DateTime.UtcNow.AddHours(4),
            Seats = Enumerable.Range(1, 10)
                .Select(n => new DatabaseSeat
                {
                    Number = n,
                    Type = SeatType.Free,
                    ClientId = null,
                })
                .ToList(),
        };

        context.Sessions.Add(session);
        await context.SaveChangesAsync(token);
    }
}
