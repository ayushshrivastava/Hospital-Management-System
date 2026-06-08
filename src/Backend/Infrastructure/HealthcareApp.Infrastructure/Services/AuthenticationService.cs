using HealthcareApp.Application.DTOs.Auth;
using HealthcareApp.Domain.Entities;
using HealthcareApp.Domain.Enums;
using HealthcareApp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HealthcareApp.Infrastructure.Services;

public class PasswordService : IPasswordService
{
    public string HashPassword(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password);
    }

    public bool VerifyPassword(string password, string hash)
    {
        return BCrypt.Net.BCrypt.Verify(password, hash);
    }
}

public interface IPasswordService
{
    string HashPassword(string password);
    bool VerifyPassword(string password, string hash);
}

public class AuthenticationService : IAuthenticationService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly ITokenService _tokenService;
    private readonly IPasswordService _passwordService;

    public AuthenticationService(
        ApplicationDbContext dbContext,
        ITokenService tokenService,
        IPasswordService passwordService)
    {
        _dbContext = dbContext;
        _tokenService = tokenService;
        _passwordService = passwordService;
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await _dbContext.Users
            .FirstOrDefaultAsync(u => u.Email == request.Email && !u.IsDeleted);

        if (user == null || !_passwordService.VerifyPassword(request.Password, user.PasswordHash))
        {
            return new AuthResponse
            {
                Success = false,
                Message = "Invalid email or password"
            };
        }

        if (!user.IsActive)
        {
            return new AuthResponse
            {
                Success = false,
                Message = "User account is inactive"
            };
        }

        var accessToken = _tokenService.GenerateAccessToken(user);
        var refreshToken = _tokenService.GenerateRefreshToken(user.Id);

        await _tokenService.SaveRefreshTokenAsync(refreshToken);

        return new AuthResponse
        {
            Success = true,
            Message = "Login successful",
            User = MapToUserDto(user),
            AccessToken = accessToken,
            RefreshToken = refreshToken.Token
        };
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        // Validate input
        if (request.Password != request.ConfirmPassword)
        {
            return new AuthResponse
            {
                Success = false,
                Message = "Passwords do not match"
            };
        }

        var existingUser = await _dbContext.Users
            .FirstOrDefaultAsync(u => u.Email == request.Email && !u.IsDeleted);

        if (existingUser != null)
        {
            return new AuthResponse
            {
                Success = false,
                Message = "Email already registered"
            };
        }

        var user = new User
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber,
            PasswordHash = _passwordService.HashPassword(request.Password),
            Role = Enum.Parse<UserRole>(request.Role),
            IsEmailVerified = false,
            IsActive = true,
            CreatedBy = "system"
        };

        _dbContext.Users.Add(user);
        await _dbContext.SaveChangesAsync();

        // Create patient or doctor profile based on role
        if (user.Role == UserRole.Patient)
        {
            var patient = new Patient
            {
                UserId = user.Id,
                DateOfBirth = DateTime.MinValue,
                BloodType = "Unknown",
                CreatedBy = "system"
            };
            _dbContext.Patients.Add(patient);
        }
        else if (user.Role == UserRole.Doctor)
        {
            var doctor = new Doctor
            {
                UserId = user.Id,
                Specialization = string.Empty,
                LicenseNumber = string.Empty,
                Status = DoctorStatus.Pending,
                CreatedBy = "system"
            };
            _dbContext.Doctors.Add(doctor);
        }

        await _dbContext.SaveChangesAsync();

        var accessToken = _tokenService.GenerateAccessToken(user);
        var refreshToken = _tokenService.GenerateRefreshToken(user.Id);
        await _tokenService.SaveRefreshTokenAsync(refreshToken);

        return new AuthResponse
        {
            Success = true,
            Message = "Registration successful",
            User = MapToUserDto(user),
            AccessToken = accessToken,
            RefreshToken = refreshToken.Token
        };
    }

    public async Task<AuthResponse> RefreshTokenAsync(string refreshToken)
    {
        var storedToken = await _dbContext.RefreshTokens
            .Include(rt => rt.User)
            .FirstOrDefaultAsync(rt => rt.Token == refreshToken && !rt.IsRevoked);

        if (storedToken == null || storedToken.ExpiryDate < DateTime.UtcNow)
        {
            return new AuthResponse
            {
                Success = false,
                Message = "Invalid or expired refresh token"
            };
        }

        var user = storedToken.User;
        var newAccessToken = _tokenService.GenerateAccessToken(user!);
        var newRefreshToken = _tokenService.GenerateRefreshToken(user.Id);

        storedToken.IsRevoked = true;
        await _tokenService.SaveRefreshTokenAsync(newRefreshToken);
        await _dbContext.SaveChangesAsync();

        return new AuthResponse
        {
            Success = true,
            Message = "Token refreshed successfully",
            User = MapToUserDto(user),
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken.Token
        };
    }

    public async Task LogoutAsync(Guid userId)
    {
        var refreshTokens = await _dbContext.RefreshTokens
            .Where(rt => rt.UserId == userId && !rt.IsRevoked)
            .ToListAsync();

        foreach (var token in refreshTokens)
        {
            token.IsRevoked = true;
        }

        await _dbContext.SaveChangesAsync();
    }

    private static UserDto MapToUserDto(User user)
    {
        return new UserDto
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            Role = user.Role.ToString(),
            IsEmailVerified = user.IsEmailVerified,
            IsActive = user.IsActive
        };
    }
}

