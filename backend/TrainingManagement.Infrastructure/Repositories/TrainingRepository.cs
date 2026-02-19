using Microsoft.EntityFrameworkCore;
using TrainingManagement.Application.Abstractions;
using TrainingManagement.Domain.Entities;
using TrainingManagement.Infrastructure.Data;

namespace TrainingManagement.Infrastructure.Repositories;

public sealed class TrainingRepository : ITrainingRepository
{
    private readonly AppDbContext _db;

    public TrainingRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<List<Training>> GetAllAsync(CancellationToken ct) =>
        _db.Trainings.AsNoTracking().ToListAsync(ct);

    public Task<Training?> GetByIdAsync(Guid id, CancellationToken ct) =>
        _db.Trainings.FirstOrDefaultAsync(t => t.Id == id, ct);

    public async Task<Training> AddAsync(Training training, CancellationToken ct)
    {
        _db.Trainings.Add(training);
        await _db.SaveChangesAsync(ct);
        return training;
    }

    public async Task UpdateAsync(Training training, CancellationToken ct)
    {
        _db.Trainings.Update(training);
        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Training training, CancellationToken ct)
    {
        _db.Trainings.Remove(training);
        await _db.SaveChangesAsync(ct);
    }
}

