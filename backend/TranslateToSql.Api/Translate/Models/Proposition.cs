
using System;

namespace TranslateToSql.Api.Translate.Models;

public class Proposition
{
    public string Id { get; set; } = string.Empty;
    public string Question { get; set; } = string.Empty;
    public string ProposalText {  get; set; } = string.Empty;
    public string? SqlGenerated {  get; set; }
    public string Intent { get; set; } = "unknown";
    public string Statut { get; set; } = "pending";
    public DateTime DateCreation { get; set; }
    public DateTime DateExpiration { get; set; }
    public DateTime? DateDecision { get; set; }
}
