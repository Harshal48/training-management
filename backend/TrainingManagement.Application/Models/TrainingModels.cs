using TrainingManagement.Domain.Entities;

namespace TrainingManagement.Application.Models;

public sealed record TrainingDto(
    Guid Id,
    string Name,
    string Url,
    TrainingMode Mode,
    string Platform,
    DateTime ExpectedStartDate,
    DateTime ExpectedEndDate
);

public sealed record CreateTrainingRequest(
    string Name,
    string Url,
    TrainingMode Mode,
    string Platform,
    DateTime ExpectedStartDate,
    DateTime ExpectedEndDate
);

public sealed record UpdateTrainingRequest(
    string Name,
    string Url,
    TrainingMode Mode,
    string Platform,
    DateTime ExpectedStartDate,
    DateTime ExpectedEndDate
);

