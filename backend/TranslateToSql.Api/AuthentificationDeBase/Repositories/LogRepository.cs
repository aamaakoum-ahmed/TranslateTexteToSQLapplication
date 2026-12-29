using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using TranslateToSql.Api.AuthentificationDeBase.Data;
using TranslateToSql.Api.AuthentificationDeBase.Models;

namespace TranslateToSql.Api.AuthentificationDeBase.Repositories;

public class LogRepository
{
    private readonly LogDbContext _context;

    public LogRepository(LogDbContext context) => _context = context;

    /// <summary>Enregistre une connexion réussie et calcule le compteur 24h glissant.</summary>
    public async Task EnregistrerConnexionReussieAsync(
        string email, string role, string? ip, string? userAgent)
    {
        var now = DateTime.UtcNow;
        var seuil = now.AddHours(-24);

        // Fenêtre glissante : nombre de connexions dans les dernières 24h (avant celle-ci)
        var nb24h = await _context.LogsConnexion
            .CountAsync(l => l.Email == email && l.DateConnexion >= seuil);

        var log = new LogConnexion
        {
            Email = email,
            Role = role,
            DateConnexion = now,
            NbConnexion24h = nb24h + 1,
            IpSource = ip,
            UserAgent = userAgent
        };

        _context.LogsConnexion.Add(log);
        await _context.SaveChangesAsync();
    }

    /// <summary>Enregistre une tentative échouée (email inexistant ou mauvais MDP).</summary>
    public async Task EnregistrerTentativeEchoueeAsync(
        string emailSaisi, string raison, string? ip, string? userAgent)
    {
        var log = new LogTentativeEchouee
        {
            EmailSaisi = emailSaisi,
            Raison = raison,
            DateTentative = DateTime.UtcNow,
            IpSource = ip,
            UserAgent = userAgent
        };

        _context.LogsTentativesEchouees.Add(log);
        await _context.SaveChangesAsync();
    }
}