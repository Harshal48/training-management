using TrainingManagement.Application.Abstractions;
using TrainingManagement.Domain.Entities;

namespace TrainingManagement.Tests.Fakes;

public sealed class FakeUserRepository : IUserRepository
{
    private readonly List<AppUser> _users;

    public FakeUserRepository(IEnumerable<AppUser> users)
    {
        _users = users.ToList();
    }

    public Task<AppUser?> GetByUserNameAsync(string userName, CancellationToken ct) =>
        Task.FromResult(_users.FirstOrDefault(u => u.UserName == userName));

    public Task<AppUser?> GetByIdAsync(Guid id, CancellationToken ct) =>
        Task.FromResult(_users.FirstOrDefault(u => u.Id == id));

    public Task<List<AppUser>> GetAllAsync(CancellationToken ct) =>
        Task.FromResult(_users.ToList());
}

