using Microsoft.AspNetCore.Mvc;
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
        try
        {
            var res = await _auth.LoginAsync(req);
            return res.Success ? Ok(res) : Unauthorized(res);
        }
        catch
        {
            return StatusCode(500, new LoginResponse { Success = false, Message = "Service temporairement indisponible." });
        }
    }
     /*Un ajout temporaire  */
    [HttpGet("hash/{pwd}")]
    public IActionResult Hash(string pwd)
    {
        return Ok(new { hash = BCrypt.Net.BCrypt.HashPassword(pwd, 11) });
    }
}