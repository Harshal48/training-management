using TrainingManagement.Application.Models;
using TrainingManagement.Application.Services;
using TrainingManagement.Domain;
using TrainingManagement.Domain.Entities;
using TrainingManagement.Infrastructure.Security;
using TrainingManagement.Tests.Fakes;
using Xunit;

namespace TrainingManagement.Tests;

public sealed class AuthServiceTests
{
    [Fact]
    public async Task Login_should_return_token_for_valid_credentials()
    {
        var hasher = new BcryptPasswordHasher();
        var user = new AppUser
        {
            Id = Guid.NewGuid(),
            UserName = "admin",
            PasswordHash = hasher.Hash("Admin@123"),
            Role = UserRoles.Admin
        };

        var users = new FakeUserRepository(new[] { user });
        var jwt = new FakeJwtTokenService();

        var svc = new AuthService(users, hasher, jwt);

        var res = await svc.LoginAsync(new LoginRequest("admin", "Admin@123"), CancellationToken.None);

        Assert.NotNull(res);
        Assert.Equal("admin", res!.UserName);
        Assert.Equal(UserRoles.Admin, res.Role);
        Assert.Contains("token-for-admin", res.Token);
    }

    [Fact]
    public async Task Login_should_return_null_for_invalid_credentials()
    {
        var hasher = new BcryptPasswordHasher();
        var user = new AppUser
        {
            Id = Guid.NewGuid(),
            UserName = "user",
            PasswordHash = hasher.Hash("User@123"),
            Role = UserRoles.User
        };

        var users = new FakeUserRepository(new[] { user });
        var jwt = new FakeJwtTokenService();
        var svc = new AuthService(users, hasher, jwt);

        var res = await svc.LoginAsync(new LoginRequest("user", "wrong"), CancellationToken.None);

        Assert.Null(res);
    }
}

