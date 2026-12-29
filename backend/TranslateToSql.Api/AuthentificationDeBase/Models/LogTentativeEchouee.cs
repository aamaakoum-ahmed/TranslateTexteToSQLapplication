using System;

namespace TranslateToSql.Api.AuthentificationDeBase.Models;

public class LogTentativeEchouee
{
    public int Id { get; set; }
    public string EmailSaisi {  get; set; } = string.Empty;
    public string Raison {  get; set; } = string.Empty ;
    public DateTime DateTentative { get; set; }
    public string? IpSource { get; set; }
    public string? UserAgent { get; set; }
}