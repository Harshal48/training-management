using TrainingManagement.Domain.Entities;

namespace TrainingManagement.Application.Models;

public sealed record UserTrainingDto(
    Guid TrainingId,
    string TrainingName,
    string TrainingUrl,
    TrainingMode Mode,
    string Platform,
    DateTime ExpectedStartDate,
    DateTime ExpectedEndDate,
    TrainingStatus Status,
    DateTime AssignedAtUtc,
    DateTime? UpdatedAtUtc
);

public sealed record UpdateMyTrainingStatusRequest(TrainingStatus Status);

public sealed record AssignTrainingRequest(Guid UserId, Guid TrainingId);

public sealed record AdminTrainingStatusRowDto(
    Guid UserId,
    string UserName,
    string Role,
    Guid TrainingId,
    string TrainingName,
    TrainingStatus Status,
    DateTime AssignedAtUtc,
    DateTime? UpdatedAtUtc
);

