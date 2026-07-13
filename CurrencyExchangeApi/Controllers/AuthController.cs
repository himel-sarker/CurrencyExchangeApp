using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using CurrencyExchangeApi.Models;

namespace CurrencyExchangeApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IConfiguration config) : ControllerBase
{
    // POST: /api/auth/login
    // Reads credentials from configuration — no DB involved, as required.
    [HttpPost("login")]
    public ActionResult<LoginResponse> Login([FromBody] LoginRequest req)
    {
        // Look up the password for the supplied username in config
        var storedPassword = config[$"Users:{req.Username}"];

        // Fail fast & generic — never tell the user which one was wrong
        if (string.IsNullOrEmpty(storedPassword) || storedPassword != req.Password)
            return Unauthorized(new ErrorResponse("Invalid username or password."));

        var token = GenerateJwt(req.Username);
        return Ok(new LoginResponse(token, DateTime.UtcNow.AddMinutes(
            config.GetValue<int>("JWT:ExpiresMinutes"))));
    }

    private string GenerateJwt(string username)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["JWT:Secret"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, username),
            new Claim(JwtRegisteredClaimNames.UniqueName, username),
            new Claim(ClaimTypes.Name, username)
        };

        var token = new JwtSecurityToken(
            issuer: config["JWT:Issuer"],
            audience: config["JWT:Issuer"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(config.GetValue<int>("JWT:ExpiresMinutes")),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}