using System.Threading;
using System.Threading.Tasks;
using TranslateToSql.Api.Translate.Dtos;

namespace TranslateToSql.Api.Translate.Services;

public interface ITranslateService
{
    Task<AskResponse> AskAsync(AskRequest req, CancellationToken ct = default);
    Task<ConfirmResponse> ConfirmAsync(ConfirmRequest req, CancellationToken ct = default);
}