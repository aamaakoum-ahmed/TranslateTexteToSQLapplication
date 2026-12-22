namespace TranslateToSql.Api.AuthentificationDeBase.Models;

public class DbUtilisateur
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string MotDePasseHash { get; set; } = string.Empty;
    public string? Nom { get; set; }
    public DateTime DateCreation { get; set; }
}