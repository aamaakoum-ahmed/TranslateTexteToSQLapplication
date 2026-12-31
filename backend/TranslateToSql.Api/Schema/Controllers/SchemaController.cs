using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using TranslateToSql.Api.Schema.Services;

namespace TranslateToSql.Api.Schema.Controllers;

[ApiController]
[Route("api/schema")]
public class SchemaController : ControllerBase
{
    private readonly ISchemaService _schemaService;
    public SchemaController(ISchemaService schemaService)
    {
        _schemaService = schemaService;
    }

    [HttpGet("tables")]
    public async Task<IActionResult> GetTables(CancellationToken ct)
    {
        try
        {
            var dto = await _schemaService.GetTablesAsync(ct);
            return Ok(dto);
        }
        catch (Exception ex)
        {
            return StatusCode(503, new { error = "Service de Schema indisponible ", detail = ex.Message });
        }
    }

    [HttpPost("refresh")]
    public IActionResult Refresh()
    {
        _schemaService.InvalidateCache();
        return Ok(new { message = "Cache du Schema Invalide" });
    }
}