using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrainingManagement.Application.Models;
using TrainingManagement.Application.Services;
using TrainingManagement.Domain;

namespace TrainingManagement.Api.Controllers;

[Authorize(Roles = UserRoles.Admin)]
[Route("api/users")]
public sealed class UsersController : ApiControllerBase
{
    private readonly UserService _users;

    public UsersController(UserService users)
    {
        _users = users;
    }

    [HttpGet]
    public async Task<ActionResult<List<UserSummaryDto>>> GetAll(CancellationToken ct)
    {
        var result = await _users.GetAllUsersAsync(ct);
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<UserSummaryDto>> Create([FromBody] CreateUserRequest request, CancellationToken ct)
    {
        var (ok, error, created) = await _users.CreateAsync(request, ct);
        if (!ok)
            return BadRequest(new { message = error ?? "Failed to create user." });

        return CreatedAtAction(nameof(GetAll), created);
    }
}

