namespace TranslateToSql.Api.Translate.Dtos;

public class AskResponse
{
    public string ProposalId { get; set; } = string.Empty;
    public string ProposalText { get; set; } = string.Empty;
    public string[] Actions { get; set; } = new[] { "OK", "NON" };
}