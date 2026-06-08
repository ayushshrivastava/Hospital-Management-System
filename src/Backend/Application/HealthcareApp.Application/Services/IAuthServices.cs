using HealthcareApp.Application.DTOs.Auth;
using HealthcareApp.Domain.Entities;

namespace HealthcareApp.Application.Services;

public interface ITokenService
{
    string GenerateAccessToken(User user);
    RefreshToken GenerateRefreshToken(Guid userId);
    bool ValidateRefreshToken(string token);
    Task<bool> SaveRefreshTokenAsync(RefreshToken refreshToken);
}

public interface IAuthenticationService
{
    Task<AuthResponse> LoginAsync(LoginRequest request);
    Task<AuthResponse> RegisterAsync(RegisterRequest request);
    Task<AuthResponse> RefreshTokenAsync(string refreshToken);
    Task LogoutAsync(Guid userId);
}

public interface IPasswordService
{
    string HashPassword(string password);
    bool VerifyPassword(string password, string hash);
}

