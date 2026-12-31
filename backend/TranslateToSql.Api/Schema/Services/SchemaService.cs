using Microsoft.Extensions.Caching.Memory;
using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using TranslateToSql.Api.Schema.Dtos;

namespace TranslateToSql.Api.Schema.Services;

public class SchemaService : ISchemaService
{
    private const string CacheKey = "pg_schema_tables";
    private static readonly TimeSpan CacheTtl = TimeSpan.FromMinutes(5);

    private readonly HttpClient _http;
    private readonly IMemoryCache _cache;
    private readonly ILogger<SchemaService> _logger;
    private readonly string _internalApiKey;
    private readonly string _pythonBaseUrl;

    public SchemaService(
        HttpClient http,
        IMemoryCache cache,
        ILogger<SchemaService> logger,
        IConfiguration config)
    {
        _http = http;
        _cache = cache;
        _logger = logger;
        _internalApiKey = config["InternalApi:Key"] ?? throw new InvalidOperationException("InternalApi:Key manquant");
        _pythonBaseUrl = config["InternalApi:PythonBaseUrl"] ?? "http://localhost:8000";
    }

    public async Task<TablesResponseDto> GetTablesAsync(CancellationToken ct = default)
    {
        if (_cache.TryGetValue(CacheKey, out TablesResponseDto? cached) && cached != null)
        {
            _logger.LogInformation("Schéma servi depuis le cache");
            return cached;
        }

        _logger.LogInformation("Schéma non trouvé en cache — appel Python {Url}", _pythonBaseUrl);
        var dto = await FetchFromPythonAsync(ct);

        _cache.Set(CacheKey, dto, CacheTtl);
        return dto;
    }

    public void InvalidateCache()
    {
        _cache.Remove(CacheKey);
        _logger.LogInformation("Cache du schéma invalidé");
    }

    private async Task<TablesResponseDto> FetchFromPythonAsync(CancellationToken ct)
    {
        using var req = new HttpRequestMessage(HttpMethod.Get, $"{_pythonBaseUrl}/schema/tables");
        req.Headers.Add("X-Internal-Api-Key", _internalApiKey);

        using var resp = await _http.SendAsync(req, ct);
        resp.EnsureSuccessStatusCode();

        var json = await resp.Content.ReadAsStringAsync(ct);
        var dto = JsonSerializer.Deserialize<TablesResponseDto>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        return dto ?? new TablesResponseDto();
    }
}