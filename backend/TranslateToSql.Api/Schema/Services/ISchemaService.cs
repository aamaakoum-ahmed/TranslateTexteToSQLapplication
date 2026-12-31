using System.Threading;
using System.Threading.Tasks;
using TranslateToSql.Api.Schema.Dtos;

namespace TranslateToSql.Api.Schema.Services;

public interface ISchemaService
{
    Task<TablesResponseDto> GetTablesAsync(CancellationToken ct = default);
    void InvalidateCache();
}