using TrainingManagement.Application.Abstractions;
using TrainingManagement.Domain.Entities;

namespace TrainingManagement.Tests.Fakes;

public sealed class FakeJwtTokenService : IJwtTokenService
{
    public string CreateToken(AppUser user) => $"token-for-{user.UserName}";
}

