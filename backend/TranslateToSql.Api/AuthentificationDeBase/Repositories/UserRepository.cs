using Microsoft.EntityFrameworkCore;
using TranslateToSql.Api.AuthentificationDeBase.Data;

namespace TranslateToSql.Api.AuthentificationDeBase.Repositories;

public record FoundUser(string MotDePasseHash, string Role);

public class UserRepository
{
    private readonly AuthDbContext _context;
    public UserRepository(AuthDbContext context) => _context = context;

    public async Task<FoundUser?> FindByEmailAsync(string email)
    {
        var admin = await _context.BdAdmins.AsNoTracking().FirstOrDefaultAsync(a => a.Email == email);
        if (admin != null) return new FoundUser(admin.MotDePasseHash, "admin");

        var user = await _context.DbUtilisateurs.AsNoTracking().FirstOrDefaultAsync(u => u.Email == email);
        if (user != null) return new FoundUser(user.MotDePasseHash, "utilisateur");

        return null;
    }
}