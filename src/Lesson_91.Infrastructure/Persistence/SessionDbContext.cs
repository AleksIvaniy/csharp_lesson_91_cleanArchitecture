using Lesson_91.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace Lesson_91.Infrastructure.Persistence;

public class SessionDbContext(DbContextOptions<SessionDbContext> options) : DbContext(options)
{
    public DbSet<DatabaseSession> Sessions => Set<DatabaseSession>();

    public DbSet<DatabaseSeat> Seats => Set<DatabaseSeat>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DatabaseSession>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasMany(e => e.Seats)
                .WithOne(e => e.Session)
                .HasForeignKey(e => e.SessionId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<DatabaseSeat>(entity =>
        {
            entity.HasKey(e => new { e.SessionId, e.Number });
            entity.HasIndex(e => new { e.SessionId, e.Number }).IsUnique();
        });
    }
}
