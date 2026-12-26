using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WhereDidMyMoneyGo.Api.Authorization;
using WhereDidMyMoneyGo.Api.Dtos;
using WhereDidMyMoneyGo.Api.Model;
using WhereDidMyMoneyGo.Api.Services;

namespace WhereDidMyMoneyGo.Api.Controllers;

[Route("api/statistics")]
[Authorize(Policy = CapabilityCodes.StatisticsView)]
public class StatisticsController : ApiControllerBase
{
    private readonly IStatisticsService _service;

    public StatisticsController(IStatisticsService service) => _service = service;

    // GET /api/statistics/by-category?year=2026&month=12&type=1
    // type: 0 = Income, 1 = Expense (defaults to Expense)
    [HttpGet("by-category")]
    public async Task<ActionResult<CategoryBreakdownResponse>> GetByCategory(
        [FromQuery] int? year,
        [FromQuery] int? month,
        [FromQuery] TransactionType type = TransactionType.Expense,
        CancellationToken ct = default)
    {
        DateTime now = DateTime.UtcNow;

        int targetYear = year ?? now.Year;
        int targetMonth = month ?? now.Month;

        return Ok(await _service.GetCategoryBreakdownAsync(GetUserId(), targetYear, targetMonth, type, ct));
    }

    // GET /api/statistics/monthly-trend?year=2026
    [HttpGet("monthly-trend")]
    public async Task<ActionResult<MonthlyTrendResponse>> GetMonthlyTrend(
        [FromQuery] int? year,
        CancellationToken ct = default)
    {
        int targetYear = year ?? DateTime.UtcNow.Year;

        return Ok(await _service.GetMonthlyTrendAsync(GetUserId(), targetYear, ct));
    }
}