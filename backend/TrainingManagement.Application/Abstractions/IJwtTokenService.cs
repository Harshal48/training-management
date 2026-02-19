using TrainingManagement.Domain.Entities;

namespace TrainingManagement.Application.Abstractions;

public interface IJwtTokenService
{
    string CreateToken(AppUser user);
}

