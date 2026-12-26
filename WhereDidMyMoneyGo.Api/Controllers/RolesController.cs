using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WhereDidMyMoneyGo.Api.Authorization;
using WhereDidMyMoneyGo.Api.Dtos;
using WhereDidMyMoneyGo.Api.Services;

namespace WhereDidMyMoneyGo.Api.Controllers;

[Route("api/admin/roles")]
[Authorize(Policy = CapabilityCodes.RolesManage)]
public class RolesController : ApiControllerBase
{
    private readonly IUserAdminService _service;

    public RolesController(IUserAdminService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<RoleResponse>>> GetAll(CancellationToken ct)
        => Ok(await _service.GetRolesAsync(ct));
}