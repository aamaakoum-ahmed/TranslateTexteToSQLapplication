using Microsoft.EntityFrameworkCore;
using TranslateToSql.Api.AuthentificationDeBase.Data;

namespace TranslateToSql.Api.AuthentificationDeBase.Repositories;

public class UserRepository
{
    private readonly AuthDbContext _context;
    public UserRepository(AuthDbContext context) => _context = context;

    public async Task<string?> FindPasswordHashByEmailAsync(string email)
    {
        var admin = await _context.BdAdmins.AsNoTracking().FirstOrDefaultAsync(a => a.Email == email);
        if (admin != null) return admin.MotDePasseHash;

        var user = await _context.DbUtilisateurs.AsNoTracking().FirstOrDefaultAsync(u => u.Email == email);
        return user?.MotDePasseHash;
    }
}