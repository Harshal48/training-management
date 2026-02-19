using TrainingManagement.Application.Abstractions;
using TrainingManagement.Application.Models;

namespace TrainingManagement.Application.Services;

public sealed class AuthService
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokens;

    public AuthService(IUserRepository users, IPasswordHasher passwordHasher, IJwtTokenService jwtTokens)
    {
        _users = users;
        _passwordHasher = passwordHasher;
        _jwtTokens = jwtTokens;
    }

    public async Task<LoginResponse?> LoginAsync(LoginRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.UserName) || string.IsNullOrWhiteSpace(request.Password))
            return null;

        var user = await _users.GetByUserNameAsync(request.UserName.Trim(), ct);
        if (user is null)
            return null;

        if (!_passwordHasher.Verify(request.Password, user.PasswordHash))
            return null;

        var token = _jwtTokens.CreateToken(user);
        return new LoginResponse(token, user.UserName, user.Role);
    }
}

