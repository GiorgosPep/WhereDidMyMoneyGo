using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WhereDidMyMoneyGo.Api.Authorization;
using WhereDidMyMoneyGo.Api.Dtos;
using WhereDidMyMoneyGo.Api.Services;

namespace WhereDidMyMoneyGo.Api.Controllers;

[Route("api/profile")]
[Authorize(Policy = CapabilityCodes.ProfileManage)]
public class ProfileController : ApiControllerBase
{
    private readonly IProfileService _service;

    public ProfileController(IProfileService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<ProfileResponse>> Get(CancellationToken ct)
        => Ok(await _service.GetAsync(GetUserId(), ct));

    [HttpPut]
    public async Task<ActionResult<ProfileResponse>> Update(
        [FromBody] UpdateProfileRequest request, CancellationToken ct)
        => Ok(await _service.UpdateAsync(GetUserId(), request, ct));
}