using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrainingManagement.Application.Models;
using TrainingManagement.Application.Services;

namespace TrainingManagement.Api.Controllers;

[Authorize]
[Route("api/my/trainings")]
public sealed class MyTrainingsController : ApiControllerBase
{
    private readonly UserTrainingService _userTrainings;

    public MyTrainingsController(UserTrainingService userTrainings)
    {
        _userTrainings = userTrainings;
    }

    [HttpGet]
    public async Task<ActionResult<List<UserTrainingDto>>> GetMine(CancellationToken ct)
    {
        var userId = GetUserId();
        var items = await _userTrainings.GetForUserAsync(userId, ct);
        return Ok(items);
    }

    [HttpPut("{trainingId:guid}/status")]
    public async Task<IActionResult> UpdateStatus(Guid trainingId, [FromBody] UpdateMyTrainingStatusRequest request, CancellationToken ct)
    {
        var userId = GetUserId();
        var ok = await _userTrainings.UpdateMyStatusAsync(userId, trainingId, request.Status, ct);
        return ok ? NoContent() : NotFound();
    }
}

