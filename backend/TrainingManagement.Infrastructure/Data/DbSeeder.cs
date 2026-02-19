using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TrainingManagement.Application.Abstractions;
using TrainingManagement.Domain;
using TrainingManagement.Domain.Entities;

namespace TrainingManagement.Infrastructure.Data;

public sealed class DbSeeder
{
    private readonly AppDbContext _db;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ILogger<DbSeeder> _logger;

    public DbSeeder(AppDbContext db, IPasswordHasher passwordHasher, ILogger<DbSeeder> logger)
    {
        _db = db;
        _passwordHasher = passwordHasher;
        _logger = logger;
    }

    public async Task SeedAsync(CancellationToken ct)
    {
        // For a simple beginner-friendly demo: auto-create DB + seed basic data.
        await _db.Database.EnsureCreatedAsync(ct);

        if (!await _db.Users.AnyAsync(ct))
        {
            _db.Users.AddRange(
                new AppUser
                {
                    Id = Guid.NewGuid(),
                    UserName = "admin",
                    PasswordHash = _passwordHasher.Hash("Admin@123"),
                    Role = UserRoles.Admin
                },
                new AppUser
                {
                    Id = Guid.NewGuid(),
                    UserName = "user",
                    PasswordHash = _passwordHasher.Hash("User@123"),
                    Role = UserRoles.User
                }
            );
        }

        if (!await _db.Trainings.AnyAsync(ct))
        {
            _db.Trainings.AddRange(
                new Training
                {
                    Id = Guid.NewGuid(),
                    Name = "Angular Basics",
                    Url = "https://angular.dev/",
                    Mode = TrainingMode.Virtual,
                    Platform = "Angular Docs",
                    ExpectedStartDate = DateTime.Today,
                    ExpectedEndDate = DateTime.Today.AddDays(7)
                },
                new Training
                {
                    Id = Guid.NewGuid(),
                    Name = ".NET Web API Basics",
                    Url = "https://learn.microsoft.com/aspnet/core/web-api/",
                    Mode = TrainingMode.Virtual,
                    Platform = "Microsoft Learn",
                    ExpectedStartDate = DateTime.Today.AddDays(1),
                    ExpectedEndDate = DateTime.Today.AddDays(10)
                }
            );
        }

        await _db.SaveChangesAsync(ct);

        _logger.LogInformation("Database seed completed.");
    }
}

