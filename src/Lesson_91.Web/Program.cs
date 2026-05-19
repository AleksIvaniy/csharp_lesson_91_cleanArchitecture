using Lesson_91.Core.Application.Abstractions;
using Lesson_91.Core.Application.Services;
using Lesson_91.Infrastructure.Persistence;
using Lesson_91.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("Cinema")
    ?? "Data Source=cinema.db";

builder.Services.AddDbContext<SessionDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddScoped<ISessionRepository, SessionRepository>();
builder.Services.AddScoped<ISeatService, SeatService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<SessionDbContext>();
    await db.Database.EnsureCreatedAsync();
    await CinemaDataSeeder.SeedAsync(db);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
