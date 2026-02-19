using TrainingManagement.Application.Abstractions;
using TrainingManagement.Application.Models;
using TrainingManagement.Domain.Entities;

namespace TrainingManagement.Application.Services;

public sealed class UserTrainingService
{
    private readonly IUserTrainingRepository _userTrainings;

    public UserTrainingService(IUserTrainingRepository userTrainings)
    {
        _userTrainings = userTrainings;
    }

    public async Task<List<UserTrainingDto>> GetForUserAsync(Guid userId, CancellationToken ct)
    {
        var items = await _userTrainings.GetForUserAsync(userId, ct);
        return items
            .OrderBy(ut => ut.Training!.ExpectedStartDate)
            .Select(ToUserTrainingDto)
            .ToList();
    }

    public async Task<bool> UpdateMyStatusAsync(Guid userId, Guid trainingId, TrainingStatus status, CancellationToken ct)
    {
        var item = await _userTrainings.GetAsync(userId, trainingId, ct);
        if (item is null)
            return false;

        item.Status = status;
        item.UpdatedAtUtc = DateTime.UtcNow;
        await _userTrainings.UpdateAsync(item, ct);
        return true;
    }

    public async Task AssignAsync(Guid userId, Guid trainingId, CancellationToken ct)
    {
        await _userTrainings.AssignAsync(userId, trainingId, ct);
    }

    public async Task<bool> RemoveAsync(Guid userId, Guid trainingId, CancellationToken ct)
    {
        var item = await _userTrainings.GetAsync(userId, trainingId, ct);
        if (item is null)
            return false;

        await _userTrainings.RemoveAsync(item, ct);
        return true;
    }

    public async Task<List<AdminTrainingStatusRowDto>> GetAdminStatusRowsAsync(CancellationToken ct)
    {
        var items = await _userTrainings.GetAllWithUserAndTrainingAsync(ct);
        return items
            .OrderBy(i => i.User!.UserName)
            .ThenBy(i => i.Training!.Name)
            .Select(i => new AdminTrainingStatusRowDto(
                i.UserId,
                i.User!.UserName,
                i.User!.Role,
                i.TrainingId,
                i.Training!.Name,
                i.Status,
                i.AssignedAtUtc,
                i.UpdatedAtUtc
            ))
            .ToList();
    }

    private static UserTrainingDto ToUserTrainingDto(UserTraining ut) =>
        new(
            ut.TrainingId,
            ut.Training!.Name,
            ut.Training!.Url,
            ut.Training!.Mode,
            ut.Training!.Platform,
            ut.Training!.ExpectedStartDate,
            ut.Training!.ExpectedEndDate,
            ut.Status,
            ut.AssignedAtUtc,
            ut.UpdatedAtUtc
        );
}

