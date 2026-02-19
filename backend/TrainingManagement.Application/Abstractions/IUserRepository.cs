using TrainingManagement.Domain.Entities;

namespace TrainingManagement.Application.Abstractions;

public interface IUserRepository
{
    Task<AppUser?> GetByUserNameAsync(string userName, CancellationToken ct);
    Task<AppUser?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<List<AppUser>> GetAllAsync(CancellationToken ct);
    Task<AppUser> AddAsync(AppUser user, CancellationToken ct);
}

