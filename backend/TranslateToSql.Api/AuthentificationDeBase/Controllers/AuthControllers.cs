using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using TranslateToSql.Api.AuthentificationDeBase.Dtos;
using TranslateToSql.Api.AuthentificationDeBase.Services;

namespace TranslateToSql.Api.AuthentificationDeBase.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _auth;
    public AuthController(AuthService auth) => _auth = auth;

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest req)
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        var userAgent = Request.Headers["User-Agent"].ToString();

        try
        {
            var res = await _auth.LoginAsync(req, ip, userAgent);
            return res.Success ? Ok(res) : Unauthorized(res);
        }
        catch
        {
            return StatusCode(500, new LoginResponse
            {
                Success = false,
                Message = "Service temporairement indisponible."
            });
        }
    }

    // ajout temporaire (endpoint dans API
    [HttpGet("hash/{pwd}")]
    public IActionResult Hash(string pwd)
    => Ok(new { hash = BCrypt.Net.BCrypt.HashPassword(pwd, 11) });
}