using TranslateToSql.Api.AuthentificationDeBase.Dtos;
using TranslateToSql.Api.AuthentificationDeBase.Repositories;

namespace TranslateToSql.Api.AuthentificationDeBase.Services;

public class AuthService
{
    private readonly UserRepository _repo;
    public AuthService(UserRepository repo) => _repo = repo;

    public async Task<LoginResponse> LoginAsync(LoginRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrWhiteSpace(req.Password))
            return new LoginResponse { Success = false, Message = "Champs obligatoires." };

        var hash = await _repo.FindPasswordHashByEmailAsync(req.Email);
        if (hash == null)
            return new LoginResponse { Success = false, Message = "Email ou mot de passe incorrect." };

        bool ok = BCrypt.Net.BCrypt.Verify(req.Password, hash);
        return ok
            ? new LoginResponse { Success = true, Message = "Connexion réussie." }
            : new LoginResponse { Success = false, Message = "Email ou mot de passe incorrect." };
    }
}