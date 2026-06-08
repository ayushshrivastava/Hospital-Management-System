using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using HealthcareApp.Application.DTOs.Auth;
using HealthcareApp.Application.Services;
using HealthcareApp.Domain.Entities;
using HealthcareApp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace HealthcareApp.Infrastructure.Services;

public class TokenService : ITokenService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly string _jwtSecret;
    private readonly string _jwtIssuer;
    private readonly string _jwtAudience;
    private readonly int _jwtExpirationMinutes;
    private readonly int _refreshTokenExpirationDays;

    public TokenService(
        ApplicationDbContext dbContext,
        string jwtSecret,
        string jwtIssuer,
        string jwtAudience,
        int jwtExpirationMinutes = 15,
        int refreshTokenExpirationDays = 7)
    {
        _dbContext = dbContext;
        _jwtSecret = jwtSecret;
        _jwtIssuer = jwtIssuer;
        _jwtAudience = jwtAudience;
        _jwtExpirationMinutes = jwtExpirationMinutes;
        _refreshTokenExpirationDays = refreshTokenExpirationDays;
    }

    public string GenerateAccessToken(User user)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_jwtSecret);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.GivenName, user.FirstName),
            new Claim(ClaimTypes.Surname, user.LastName),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        };

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddMinutes(_jwtExpirationMinutes),
            Issuer = _jwtIssuer,
            Audience = _jwtAudience,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }

    public RefreshToken GenerateRefreshToken(Guid userId)
    {
        var refreshToken = new RefreshToken
        {
            UserId = userId,
            Token = Convert.ToBase64String(new byte[32]),
            ExpiryDate = DateTime.UtcNow.AddDays(_refreshTokenExpirationDays),
            IsRevoked = false
        };

        // Regenerate if token already exists (unlikely but safer)
        using (var rng = new System.Security.Cryptography.RNGCryptoServiceProvider())
        {
            byte[] tokenBuffer = new byte[32];
            rng.GetBytes(tokenBuffer);
            refreshToken.Token = Convert.ToBase64String(tokenBuffer);
        }

        return refreshToken;
    }

    public bool ValidateRefreshToken(string token)
    {
        var refreshToken = _dbContext.RefreshTokens
            .FirstOrDefault(rt => rt.Token == token && !rt.IsRevoked);

        return refreshToken != null && refreshToken.ExpiryDate > DateTime.UtcNow;
    }

    public async Task<bool> SaveRefreshTokenAsync(RefreshToken refreshToken)
    {
        _dbContext.RefreshTokens.Add(refreshToken);
        await _dbContext.SaveChangesAsync();
        return true;
    }
}

