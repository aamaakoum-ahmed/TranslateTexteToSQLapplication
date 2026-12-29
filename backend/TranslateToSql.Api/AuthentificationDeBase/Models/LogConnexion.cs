

namespace TranslateToSql.Api.AuthentificationDeBase.Models;

public class LogConnexion
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public DateTime DateConnexion {  get; set; }
    public int NbConnexion24h { get; set; }
    public string? IpSource { get; set; }
    public string? UserAgent { get; set; }
}