using Microsoft.EntityFrameworkCore;
using TrainingManagement.Application.Abstractions;
using TrainingManagement.Domain.Entities;
using TrainingManagement.Infrastructure.Data;

namespace TrainingManagement.Infrastructure.Repositories;

public sealed class UserTrainingRepository : IUserTrainingRepository
{
    private readonly AppDbContext _db;

    public UserTrainingRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<List<UserTraining>> GetForUserAsync(Guid userId, CancellationToken ct) =>
        _db.UserTrainings
            .AsNoTracking()
            .Include(ut => ut.Training)
            .Where(ut => ut.UserId == userId)
            .ToListAsync(ct);

    public Task<UserTraining?> GetAsync(Guid userId, Guid trainingId, CancellationToken ct) =>
        _db.UserTrainings
            .Include(ut => ut.Training)
            .Include(ut => ut.User)
            .FirstOrDefaultAsync(ut => ut.UserId == userId && ut.TrainingId == trainingId, ct);

    public async Task<UserTraining> AssignAsync(Guid userId, Guid trainingId, CancellationToken ct)
    {
        var existing = await _db.UserTrainings.FirstOrDefaultAsync(
            ut => ut.UserId == userId && ut.TrainingId == trainingId,
            ct
        );

        if (existing is not null)
            return existing;

        var item = new UserTraining
        {
            UserId = userId,
            TrainingId = trainingId,
            Status = TrainingStatus.NotStarted,
            AssignedAtUtc = DateTime.UtcNow,
        };

        _db.UserTrainings.Add(item);
        await _db.SaveChangesAsync(ct);
        return item;
    }

    public async Task RemoveAsync(UserTraining userTraining, CancellationToken ct)
    {
        _db.UserTrainings.Remove(userTraining);
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(UserTraining userTraining, CancellationToken ct)
    {
        _db.UserTrainings.Update(userTraining);
        await _db.SaveChangesAsync(ct);
    }

    public Task<List<UserTraining>> GetAllWithUserAndTrainingAsync(CancellationToken ct) =>
        _db.UserTrainings
            .AsNoTracking()
            .Include(ut => ut.User)
            .Include(ut => ut.Training)
            .ToListAsync(ct);
}

