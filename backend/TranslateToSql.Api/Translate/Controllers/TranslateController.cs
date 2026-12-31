using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading;
using System.Threading.Tasks;
using TranslateToSql.Api.Translate.Dtos;
using TranslateToSql.Api.Translate.Services;

namespace TranslateToSql.Api.Translate.Controllers;

[ApiController]
[Route("api/translate")]
public class TranslateController : ControllerBase
{
    private readonly ITranslateService _service;

    public TranslateController(ITranslateService service)
    {
        _service = service;
    }

    [HttpPost("ask")]
    public async Task<IActionResult> Ask([FromBody] AskRequest req, CancellationToken ct)
    {
        try
        {
            var res = await _service.AskAsync(req, ct);
            return Ok(res);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Erreur lors de l'analyse NLP", detail = ex.Message });
        }
    }

    [HttpPost("confirm")]
    public async Task<IActionResult> Confirm([FromBody] ConfirmRequest req, CancellationToken ct)
    {
        try
        {
            var res = await _service.ConfirmAsync(req, ct);
            return Ok(res);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Erreur lors de la confirmation", detail = ex.Message });
        }
    }
}