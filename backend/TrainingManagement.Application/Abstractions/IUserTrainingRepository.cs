using TrainingManagement.Domain.Entities;

namespace TrainingManagement.Application.Abstractions;

public interface IUserTrainingRepository
{
    Task<List<UserTraining>> GetForUserAsync(Guid userId, CancellationToken ct);
    Task<UserTraining?> GetAsync(Guid userId, Guid trainingId, CancellationToken ct);
    Task<UserTraining> AssignAsync(Guid userId, Guid trainingId, CancellationToken ct);
    Task RemoveAsync(UserTraining userTraining, CancellationToken ct);
    Task UpdateAsync(UserTraining userTraining, CancellationToken ct);
    Task<List<UserTraining>> GetAllWithUserAndTrainingAsync(CancellationToken ct);
}
