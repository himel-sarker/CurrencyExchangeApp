using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CurrencyExchangeApi.Models;
using CurrencyExchangeApi.Services;

namespace CurrencyExchangeApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] // 🔒 Everything here requires a valid JWT
public class CurrencyController(ICurrencyService currency) : ControllerBase
{
    // GET /api/currency/currencies
    [HttpGet("currencies")]
    public async Task<ActionResult<IReadOnlyList<string>>> GetCurrencies(CancellationToken ct)
    {
        var list = await currency.GetCurrenciesAsync(ct);
        return Ok(list);
    }

    // GET /api/currency/convert?from=USD&to=INR&amount=10
    [HttpGet("convert")]
    public async Task<ActionResult<ConvertResponse>> Convert(
        [FromQuery] string from,
        [FromQuery] string to,
        [FromQuery] decimal amount,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(to))
            return BadRequest(new ErrorResponse("'from' and 'to' are required."));

        if (amount <= 0)
            return BadRequest(new ErrorResponse("Amount must be greater than zero."));

        try
        {
            var result = await currency.ConvertAsync(from.ToUpper(), to.ToUpper(), amount, ct);
            return Ok(result);
        }
        catch
        {
            // Don't leak internals — generic message to the client.
            return StatusCode(502, new ErrorResponse("Currency service is unavailable. Please try again later."));
        }
    }
}