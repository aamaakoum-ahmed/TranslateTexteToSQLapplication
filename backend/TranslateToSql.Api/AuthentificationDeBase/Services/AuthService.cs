using TranslateToSql.Api.AuthentificationDeBase.Dtos;
using TranslateToSql.Api.AuthentificationDeBase.Repositories;

namespace TranslateToSql.Api.AuthentificationDeBase.Services;

public class AuthService
{
    private readonly UserRepository _userRepo;
    private readonly LogRepository _logRepo;

    public AuthService(UserRepository userRepo, LogRepository logRepo)
    {
        _userRepo = userRepo;
        _logRepo = logRepo;
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest req, string? ip, string? userAgent)
    {
        if (string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrWhiteSpace(req.Password))
            return new LoginResponse { Success = false, Message = "Champs obligatoires." };

        var found = await _userRepo.FindByEmailAsync(req.Email);

        // 1) Email inexistant
        if (found == null)
        {
            await _logRepo.EnregistrerTentativeEchoueeAsync(req.Email, "email_inexistant", ip, userAgent);
            return new LoginResponse { Success = false, Message = "Email ou mot de passe incorrect." };
        }

        // 2) Mot de passe incorrect
        if (!BCrypt.Net.BCrypt.Verify(req.Password, found.MotDePasseHash))
        {
            await _logRepo.EnregistrerTentativeEchoueeAsync(req.Email, "mot_de_passe_incorrect", ip, userAgent);
            return new LoginResponse { Success = false, Message = "Email ou mot de passe incorrect." };
        }

        // 3) Succès → on journalise la connexion réussie
        await _logRepo.EnregistrerConnexionReussieAsync(req.Email, found.Role, ip, userAgent);
        return new LoginResponse { Success = true, Message = "Connexion réussie." };
    }
}