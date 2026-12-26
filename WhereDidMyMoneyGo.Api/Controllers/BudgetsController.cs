using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WhereDidMyMoneyGo.Api.Authorization;
using WhereDidMyMoneyGo.Api.Dtos;
using WhereDidMyMoneyGo.Api.Services;

namespace WhereDidMyMoneyGo.Api.Controllers;

[Route("api/budgets")]
[Authorize(Policy = CapabilityCodes.BudgetsManage)]
public class BudgetsController : ApiControllerBase
{
    private readonly IBudgetService _service;

    public BudgetsController(IBudgetService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<BudgetResponse>>> GetForMonth(
        [FromQuery] int year,
        [FromQuery] int month,
        CancellationToken ct)
        => Ok(await _service.GetForUserAndMonthAsync(GetUserId(), year, month, ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BudgetResponse>> GetById(int id, CancellationToken ct)
        => Ok(await _service.GetByIdAsync(GetUserId(), id, ct));

    [HttpPost]
    public async Task<ActionResult<BudgetResponse>> Create(
        [FromBody] CreateBudgetRequest request, CancellationToken ct)
    {
        var created = await _service.CreateAsync(GetUserId(), request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<BudgetResponse>> Update(
        int id, [FromBody] UpdateBudgetRequest request, CancellationToken ct)
        => Ok(await _service.UpdateAsync(GetUserId(), id, request, ct));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await _service.DeleteAsync(GetUserId(), id, ct);
        return NoContent();
    }
}