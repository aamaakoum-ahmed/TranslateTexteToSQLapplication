namespace TranslateToSql.Api.Translate.Dtos;

public class ConfirmRequest
{
    public string ProposalId { get; set; } = string.Empty;
    public string Decision { get; set; } = string.Empty; // "OK" | "NON"
}