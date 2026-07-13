namespace CurrencyExchangeApi.Models;

public record ConvertRequest(string From, string To, decimal Amount);
public record ConvertResponse(string From, string To, decimal Amount, decimal Converted, decimal Rate, DateTime Date);