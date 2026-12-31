using Npgsql;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace TranslateToSql.Api.Translate.Services;

public class PgExecutor
{
    private readonly string _connectionString;
    private readonly ILogger<PgExecutor> _logger;
    private const int SqlTimeoutSeconds = 5;
    private const int MaxRows = 100;

    public PgExecutor(IConfiguration config, ILogger<PgExecutor> logger)
    {
        _connectionString = config.GetConnectionString("PostgresConnection")
            ?? throw new InvalidOperationException("PostgresConnection manquant");
        _logger = logger;
    }

    public async Task<(List<string> columns, List<Dictionary<string, object?>> rows)> ExecuteReadAsync(string sql, CancellationToken ct = default)
    {
        var columns = new List<string>();
        var rows = new List<Dictionary<string, object?>>();

        await using var conn = new NpgsqlConnection(_connectionString);
        await conn.OpenAsync(ct);

        await using var cmd = new NpgsqlCommand(sql, conn)
        {
            CommandTimeout = SqlTimeoutSeconds
        };

        await using var reader = await cmd.ExecuteReaderAsync(ct);

        for (int i = 0; i < reader.FieldCount; i++)
            columns.Add(reader.GetName(i));

        while (await reader.ReadAsync(ct) && rows.Count < MaxRows)
        {
            var row = new Dictionary<string, object?>();
            for (int i = 0; i < reader.FieldCount; i++)
                row[columns[i]] = reader.IsDBNull(i) ? null : reader.GetValue(i);
            rows.Add(row);
        }

        return (columns, rows);
    }
}