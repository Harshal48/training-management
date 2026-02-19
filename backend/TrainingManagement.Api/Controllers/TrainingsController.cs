using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrainingManagement.Application.Models;
using TrainingManagement.Application.Services;
using TrainingManagement.Domain;

namespace TrainingManagement.Api.Controllers;

[Authorize]
[Route("api/trainings")]
public sealed class TrainingsController : ApiControllerBase
{
    private readonly TrainingService _trainings;

    public TrainingsController(TrainingService trainings)
    {
        _trainings = trainings;
    }

    [HttpGet]
    public async Task<ActionResult<List<TrainingDto>>> GetAll(CancellationToken ct)
    {
        var result = await _trainings.GetAllAsync(ct);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TrainingDto>> GetById(Guid id, CancellationToken ct)
    {
        var result = await _trainings.GetByIdAsync(id, ct);
        return result is null ? NotFound() : Ok(result);
    }

    [Authorize(Roles = UserRoles.Admin)]
    [HttpPost]
    public async Task<ActionResult<TrainingDto>> Create([FromBody] CreateTrainingRequest request, CancellationToken ct)
    {
        try
        {
            var created = await _trainings.CreateAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [Authorize(Roles = UserRoles.Admin)]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTrainingRequest request, CancellationToken ct)
    {
        try
        {
            var ok = await _trainings.UpdateAsync(id, request, ct);
            return ok ? NoContent() : NotFound();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [Authorize(Roles = UserRoles.Admin)]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var ok = await _trainings.DeleteAsync(id, ct);
        return ok ? NoContent() : NotFound();
    }
}

