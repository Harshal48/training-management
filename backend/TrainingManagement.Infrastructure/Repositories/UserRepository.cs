using Microsoft.EntityFrameworkCore;
using TrainingManagement.Application.Abstractions;
using TrainingManagement.Domain.Entities;
using TrainingManagement.Infrastructure.Data;

namespace TrainingManagement.Infrastructure.Repositories;

public sealed class UserRepository : IUserRepository
{
    private readonly AppDbContext _db;

    public UserRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<AppUser?> GetByUserNameAsync(string userName, CancellationToken ct) =>
        _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.UserName == userName, ct);

    public Task<AppUser?> GetByIdAsync(Guid id, CancellationToken ct) =>
        _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id, ct);

    public Task<List<AppUser>> GetAllAsync(CancellationToken ct) =>
        _db.Users.AsNoTracking().OrderBy(u => u.UserName).ToListAsync(ct);

    public async Task<AppUser> AddAsync(AppUser user, CancellationToken ct)
    {
        _db.Users.Add(user);
        await _db.SaveChangesAsync(ct);
        return user;
    }
}

