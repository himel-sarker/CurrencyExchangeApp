namespace CurrencyExchangeApi.Models;

// Request payload for login
public record LoginRequest(string Username, string Password);

// Response after a successful login
public record LoginResponse(string Token, DateTime ExpiresAt);

// Generic error envelope so the frontend has a predictable shape
public record ErrorResponse(string Error);