using TrainingManagement.Application.Abstractions;
using TrainingManagement.Application.Models;
using TrainingManagement.Domain;
using TrainingManagement.Domain.Entities;

namespace TrainingManagement.Application.Services;

public sealed class UserService
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _passwordHasher;

    public UserService(IUserRepository users, IPasswordHasher passwordHasher)
    {
        _users = users;
        _passwordHasher = passwordHasher;
    }

    public async Task<List<UserSummaryDto>> GetAllUsersAsync(CancellationToken ct)
    {
        var items = await _users.GetAllAsync(ct);
        return items
            .OrderBy(u => u.UserName)
            .Select(u => new UserSummaryDto(u.Id, u.UserName, u.Role))
            .ToList();
    }

    public async Task<(bool ok, string? error, UserSummaryDto? created)> CreateAsync(CreateUserRequest request, CancellationToken ct)
    {
        var userName = (request.UserName ?? string.Empty).Trim();
        var password = request.Password ?? string.Empty;
        var role = (request.Role ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(userName))
            return (false, "UserName is required.", null);

        if (userName.Length > 100)
            return (false, "UserName is too long (max 100).", null);

        if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
            return (false, "Password must be at least 6 characters.", null);

        if (role != UserRoles.Admin && role != UserRoles.User)
            return (false, "Role must be Admin or User.", null);

        var existing = await _users.GetByUserNameAsync(userName, ct);
        if (existing is not null)
            return (false, "UserName already exists.", null);

        var user = new AppUser
        {
            Id = Guid.NewGuid(),
            UserName = userName,
            PasswordHash = _passwordHasher.Hash(password),
            Role = role
        };

        await _users.AddAsync(user, ct);

        return (true, null, new UserSummaryDto(user.Id, user.UserName, user.Role));
    }
}

