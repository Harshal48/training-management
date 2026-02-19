using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrainingManagement.Application.Models;
using TrainingManagement.Application.Services;
using TrainingManagement.Domain;

namespace TrainingManagement.Api.Controllers;

[Authorize(Roles = UserRoles.Admin)]
[Route("api/admin/assignments")]
public sealed class AdminAssignmentsController : ApiControllerBase
{
    private readonly UserTrainingService _userTrainings;

    public AdminAssignmentsController(UserTrainingService userTrainings)
    {
        _userTrainings = userTrainings;
    }

    [HttpPost]
    public async Task<IActionResult> Assign([FromBody] AssignTrainingRequest request, CancellationToken ct)
    {
        await _userTrainings.AssignAsync(request.UserId, request.TrainingId, ct);
        return NoContent();
    }

    [HttpDelete]
    public async Task<IActionResult> Remove([FromQuery] Guid userId, [FromQuery] Guid trainingId, CancellationToken ct)
    {
        var ok = await _userTrainings.RemoveAsync(userId, trainingId, ct);
        return ok ? NoContent() : NotFound();
    }
}

