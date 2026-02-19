using TrainingManagement.Application.Abstractions;
using TrainingManagement.Application.Models;
using TrainingManagement.Domain.Entities;

namespace TrainingManagement.Application.Services;

public sealed class TrainingService
{
    private readonly ITrainingRepository _trainings;

    public TrainingService(ITrainingRepository trainings)
    {
        _trainings = trainings;
    }

    public async Task<List<TrainingDto>> GetAllAsync(CancellationToken ct)
    {
        var items = await _trainings.GetAllAsync(ct);
        return items
            .OrderBy(t => t.ExpectedStartDate)
            .Select(ToDto)
            .ToList();
    }

    public async Task<TrainingDto?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var item = await _trainings.GetByIdAsync(id, ct);
        return item is null ? null : ToDto(item);
    }

    public async Task<TrainingDto> CreateAsync(CreateTrainingRequest request, CancellationToken ct)
    {
        Validate(request.Name, request.Url, request.Platform, request.ExpectedStartDate, request.ExpectedEndDate);

        var training = new Training
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            Url = request.Url.Trim(),
            Mode = request.Mode,
            Platform = request.Platform.Trim(),
            ExpectedStartDate = request.ExpectedStartDate.Date,
            ExpectedEndDate = request.ExpectedEndDate.Date,
        };

        var created = await _trainings.AddAsync(training, ct);
        return ToDto(created);
    }

    public async Task<bool> UpdateAsync(Guid id, UpdateTrainingRequest request, CancellationToken ct)
    {
        Validate(request.Name, request.Url, request.Platform, request.ExpectedStartDate, request.ExpectedEndDate);

        var training = await _trainings.GetByIdAsync(id, ct);
        if (training is null)
            return false;

        training.Name = request.Name.Trim();
        training.Url = request.Url.Trim();
        training.Mode = request.Mode;
        training.Platform = request.Platform.Trim();
        training.ExpectedStartDate = request.ExpectedStartDate.Date;
        training.ExpectedEndDate = request.ExpectedEndDate.Date;

        await _trainings.UpdateAsync(training, ct);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct)
    {
        var training = await _trainings.GetByIdAsync(id, ct);
        if (training is null)
            return false;

        await _trainings.DeleteAsync(training, ct);
        return true;
    }

    private static TrainingDto ToDto(Training t) =>
        new(
            t.Id,
            t.Name,
            t.Url,
            t.Mode,
            t.Platform,
            t.ExpectedStartDate,
            t.ExpectedEndDate
        );

    private static void Validate(string name, string url, string platform, DateTime start, DateTime end)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Training Name is required.", nameof(name));
        if (string.IsNullOrWhiteSpace(url))
            throw new ArgumentException("Training URL is required.", nameof(url));
        if (string.IsNullOrWhiteSpace(platform))
            throw new ArgumentException("Platform is required.", nameof(platform));
        if (end.Date < start.Date)
            throw new ArgumentException("Expected End Date must be on/after Expected Start Date.");
    }
}

