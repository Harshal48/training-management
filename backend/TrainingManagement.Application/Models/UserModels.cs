namespace TrainingManagement.Application.Models;

public sealed record UserSummaryDto(Guid Id, string UserName, string Role);

public sealed record CreateUserRequest(string UserName, string Password, string Role);

