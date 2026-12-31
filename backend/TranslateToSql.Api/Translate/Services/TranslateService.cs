using System;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using TranslateToSql.Api.Schema.Services;
using TranslateToSql.Api.Translate.Data;
using TranslateToSql.Api.Translate.Dtos;
using TranslateToSql.Api.Translate.Models;

namespace TranslateToSql.Api.Translate.Services;

public class TranslateService : ITranslateService
{
    private readonly ISchemaService _schema;
    private readonly HttpClient _http;
    private readonly PropositionsDbContext _db;
    private readonly PgExecutor _pg;
    private readonly ILogger<TranslateService> _logger;
    private readonly string _internalApiKey;
    private readonly string _pythonBaseUrl;
    private static readonly TimeSpan ProposalTtl = TimeSpan.FromMinutes(5);

    public TranslateService(
        ISchemaService schema,
        HttpClient http,
        PropositionsDbContext db,
        PgExecutor pg,
        ILogger<TranslateService> logger,
        IConfiguration config)
    {
        _schema = schema;
        _http = http;
        _db = db;
        _pg = pg;
        _logger = logger;
        _internalApiKey = config["InternalApi:Key"] ?? throw new InvalidOperationException("InternalApi:Key manquant");
        _pythonBaseUrl = config["InternalApi:PythonBaseUrl"] ?? "http://localhost:8000";
    }

    public async Task<AskResponse> AskAsync(AskRequest req, CancellationToken ct = default)
    {
        var schema = await _schema.GetTablesAsync(ct);

        var payload = new
        {
            question = req.Question,
            schema = schema.Tables
        };
        var json = JsonSerializer.Serialize(payload);

        using var httpReq = new HttpRequestMessage(HttpMethod.Post, $"{_pythonBaseUrl}/nlp/interpret")
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };
        httpReq.Headers.Add("X-Internal-Api-Key", _internalApiKey);

        using var resp = await _http.SendAsync(httpReq, ct);
        resp.EnsureSuccessStatusCode();

        var body = await resp.Content.ReadAsStringAsync(ct);
        var nlp = JsonSerializer.Deserialize<NlpInterpretResponse>(body, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ?? new NlpInterpretResponse();

        var id = Guid.NewGuid().ToString();
        var now = DateTime.UtcNow;

        _db.Propositions.Add(new Proposition
        {
            Id = id,
            Question = req.Question,
            ProposalText = nlp.ProposalText ?? "",
            SqlGenerated = nlp.Sql,
            Intent = string.IsNullOrWhiteSpace(nlp.Intent) ? "unknown" : nlp.Intent!,
            Statut = "pending",
            DateCreation = now,
            DateExpiration = now + ProposalTtl
        });
        await _db.SaveChangesAsync(ct);

        return new AskResponse
        {
            ProposalId = id,
            ProposalText = nlp.ProposalText ?? "",
            Actions = new[] { "OK", "NON" }
        };
    }

    public async Task<ConfirmResponse> ConfirmAsync(ConfirmRequest req, CancellationToken ct = default)
    {
        var prop = await _db.Propositions.FindAsync(new object[] { req.ProposalId }, ct);
        if (prop == null)
            return new ConfirmResponse { Executed = false, Message = "Proposition introuvable." };

        if (DateTime.UtcNow > prop.DateExpiration)
        {
            prop.Statut = "expired";
            await _db.SaveChangesAsync(ct);
            return new ConfirmResponse { Executed = false, Message = "Proposition expirée." };
        }

        if (!string.Equals(req.Decision, "OK", StringComparison.OrdinalIgnoreCase))
        {
            prop.Statut = "rejected";
            prop.DateDecision = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);
            return new ConfirmResponse { Executed = false, Message = "Proposition refusée." };
        }

        if (prop.Intent != "read" || string.IsNullOrWhiteSpace(prop.SqlGenerated))
        {
            prop.Statut = "rejected";
            prop.DateDecision = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);
            return new ConfirmResponse
            {
                Executed = false,
                Message = "Vous n'avez pas les autorisations de modifier la base de données. Demandez à un administrateur."
            };
        }

        try
        {
            var (columns, rows) = await _pg.ExecuteReadAsync(prop.SqlGenerated, ct);
            prop.Statut = "executed";
            prop.DateDecision = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);

            return new ConfirmResponse
            {
                Executed = true,
                Columns = columns.ToArray(),
                Rows = rows,
                RowCount = rows.Count
            };
        }
        catch (Exception ex)
        {
            prop.Statut = "failed";
            prop.DateDecision = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);
            _logger.LogError(ex, "Erreur exécution SQL pour proposition {Id}", prop.Id);
            return new ConfirmResponse
            {
                Executed = false,
                Message = $"Erreur lors de l'exécution : {ex.Message}"
            };
        }
    }

    private class NlpInterpretResponse
    {
        public string? ProposalText { get; set; }
        public string? Sql { get; set; }
        public string? Intent { get; set; }
    }
}