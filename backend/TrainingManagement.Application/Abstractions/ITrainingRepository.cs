using TrainingManagement.Domain.Entities;

namespace TrainingManagement.Application.Abstractions;

public interface ITrainingRepository
{
    Task<List<Training>> GetAllAsync(CancellationToken ct);
    Task<Training?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<Training> AddAsync(Training training, CancellationToken ct);
    Task UpdateAsync(Training training, CancellationToken ct);
    Task DeleteAsync(Training training, CancellationToken ct);
}

