using System.Text.Json;
using CurrencyExchangeApi.Models;

namespace CurrencyExchangeApi.Services;

public interface ICurrencyService
{
    Task<IReadOnlyList<string>> GetCurrenciesAsync(CancellationToken ct = default);
    Task<ConvertResponse> ConvertAsync(string from, string to, decimal amount, CancellationToken ct = default);
}

public class CurrencyService(HttpClient http, ILogger<CurrencyService> logger) : ICurrencyService
{
    public async Task<IReadOnlyList<string>> GetCurrenciesAsync(CancellationToken ct = default)
    {
        try
        {
            // Fetch rates relative to USD to get all 160+ available currency codes
            using var res = await http.GetAsync("usd.json", ct);
            res.EnsureSuccessStatusCode();

            await using var stream = await res.Content.ReadAsStreamAsync(ct);
            using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct);

            // The API returns { "date": "...", "usd": { "bdt": 110, "eur": 0.9 ... } }
            if (doc.RootElement.TryGetProperty("usd", out var usdRates))
            {
                return usdRates.EnumerateObject()
                               .Select(p => p.Name.ToUpperInvariant())
                               .OrderBy(x => x)
                               .ToList();
            }

            throw new InvalidOperationException("Invalid API response format.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to fetch currency list.");
            throw;
        }
    }

    public async Task<ConvertResponse> ConvertAsync(string from, string to, decimal amount, CancellationToken ct = default)
    {
        try
        {
            // API expects lowercase currency codes (e.g., bdt.json)
            using var res = await http.GetAsync($"{from.ToLowerInvariant()}.json", ct);
            res.EnsureSuccessStatusCode();

            await using var stream = await res.Content.ReadAsStreamAsync(ct);
            using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct);

            // Extract the rate for the target currency
            var fromElement = doc.RootElement.GetProperty(from.ToLowerInvariant());
            var rate = fromElement.GetProperty(to.ToLowerInvariant()).GetDecimal();

            return new ConvertResponse(from.ToUpperInvariant(), to.ToUpperInvariant(), amount, Math.Round(amount * rate, 4), rate, DateTime.UtcNow);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Conversion failed for {From}->{To}", from, to);
            throw;
        }
    }
}