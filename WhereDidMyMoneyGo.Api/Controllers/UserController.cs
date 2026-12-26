using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WhereDidMyMoneyGo.Api.Authorization;
using WhereDidMyMoneyGo.Api.Dtos;
using WhereDidMyMoneyGo.Api.Services;

namespace WhereDidMyMoneyGo.Api.Controllers;

[Route("api/admin/users")]
[Authorize(Policy = CapabilityCodes.UsersManage)]
public class UsersController : ApiControllerBase
{
    private readonly IUserAdminService _service;

    public UsersController(IUserAdminService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AdminUserResponse>>> GetAll(CancellationToken ct)
        => Ok(await _service.GetAllAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AdminUserResponse>> GetById(int id, CancellationToken ct)
        => Ok(await _service.GetByIdAsync(id, ct));

    [HttpPost]
    public async Task<ActionResult<AdminUserResponse>> Create(
        [FromBody] CreateUserRequest request, CancellationToken ct)
    {
        var created = await _service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}/role")]
    public async Task<ActionResult<AdminUserResponse>> UpdateRole(
        int id, [FromBody] UpdateUserRoleRequest request, CancellationToken ct)
        => Ok(await _service.UpdateRoleAsync(id, request.Role, GetUserId(), ct));

    [HttpPut("{id:int}/status")]
    public async Task<ActionResult<AdminUserResponse>> UpdateStatus(
        int id, [FromBody] UpdateUserStatusRequest request, CancellationToken ct)
        => Ok(await _service.SetActiveAsync(id, request.IsActive, GetUserId(), ct));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await _service.DeleteAsync(id, GetUserId(), ct);
        return NoContent();
    }
}