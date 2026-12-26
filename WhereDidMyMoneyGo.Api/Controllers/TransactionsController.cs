using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WhereDidMyMoneyGo.Api.Authorization;
using WhereDidMyMoneyGo.Api.Dtos;
using WhereDidMyMoneyGo.Api.Services;

namespace WhereDidMyMoneyGo.Api.Controllers;

[Route("api/transactions")]
[Authorize(Policy = CapabilityCodes.TransactionsManage)]
public class TransactionsController : ApiControllerBase
{
    private readonly ITransactionService _service;

    public TransactionsController(ITransactionService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TransactionResponse>>> GetInRange(
        [FromQuery] DateOnly from,
        [FromQuery] DateOnly to,
        CancellationToken ct)
        => Ok(await _service.GetForUserInRangeAsync(GetUserId(), from, to, ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TransactionResponse>> GetById(int id, CancellationToken ct)
        => Ok(await _service.GetByIdAsync(GetUserId(), id, ct));

    [HttpPost]
    public async Task<ActionResult<TransactionResponse>> Create(
        [FromBody] CreateTransactionRequest request, CancellationToken ct)
    {
        var created = await _service.CreateAsync(GetUserId(), request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<TransactionResponse>> Update(
        int id, [FromBody] UpdateTransactionRequest request, CancellationToken ct)
        => Ok(await _service.UpdateAsync(GetUserId(), id, request, ct));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await _service.DeleteAsync(GetUserId(), id, ct);
        return NoContent();
    }
}