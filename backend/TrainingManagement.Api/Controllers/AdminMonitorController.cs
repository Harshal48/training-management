using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrainingManagement.Application.Models;
using TrainingManagement.Application.Services;
using TrainingManagement.Domain;

namespace TrainingManagement.Api.Controllers;

[Authorize(Roles = UserRoles.Admin)]
[Route("api/admin/monitor")]
public sealed class AdminMonitorController : ApiControllerBase
{
    private readonly UserTrainingService _userTrainings;

    public AdminMonitorController(UserTrainingService userTrainings)
    {
        _userTrainings = userTrainings;
    }

    [HttpGet("status")]
    public async Task<ActionResult<List<AdminTrainingStatusRowDto>>> GetStatus(CancellationToken ct)
    {
        var rows = await _userTrainings.GetAdminStatusRowsAsync(ct);
        return Ok(rows);
    }
}

