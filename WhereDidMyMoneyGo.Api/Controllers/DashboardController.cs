using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WhereDidMyMoneyGo.Api.Authorization;
using WhereDidMyMoneyGo.Api.Dtos;
using WhereDidMyMoneyGo.Api.Services;

namespace WhereDidMyMoneyGo.Api.Controllers;

[Route("api/dashboard")]
[Authorize(Policy = CapabilityCodes.StatisticsView)]
public class DashboardController : ApiControllerBase
{
    private readonly IDashboardService _service;

    public DashboardController(IDashboardService service) => _service = service;

    // GET /api/dashboard            -> current month
    // GET /api/dashboard?year=2026&month=11
    [HttpGet]
    public async Task<ActionResult<DashboardResponse>> Get(
        [FromQuery] int? year,
        [FromQuery] int? month,
        CancellationToken ct)
    {
        DateTime now = DateTime.UtcNow;

        int targetYear = year ?? now.Year;
        int targetMonth = month ?? now.Month;

        return Ok(await _service.GetAsync(GetUserId(), targetYear, targetMonth, ct));
    }
}