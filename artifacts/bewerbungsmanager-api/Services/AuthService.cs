using BewerbungsManager.Data;
using BewerbungsManager.DTOs.Auth;
using BewerbungsManager.Models;
using Microsoft.EntityFrameworkCore;

namespace BewerbungsManager.Services;

public class AuthService
{
    private readonly AppDbContext _db;
    private readonly JwtService _jwtService;
    private readonly IConfiguration _configuration;

    public AuthService(AppDbContext db, JwtService jwtService, IConfiguration configuration)
    {
        _db = db;
        _jwtService = jwtService;
        _configuration = configuration;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        if (await _db.Users.AnyAsync(u => u.Email == request.Email.ToLower()))
            throw new InvalidOperationException("Email is already registered.");

        var user = new User
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email.ToLower(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = "User"
        };

        _db.Users.Add(user);

        var refreshTokenStr = _jwtService.GenerateRefreshToken();
        var refreshTokenDays = int.Parse(_configuration["Jwt:RefreshTokenExpiryDays"] ?? "30");
        var refreshToken = new RefreshToken
        {
            UserId = user.Id,
            Token = refreshTokenStr,
            ExpiresAt = DateTime.UtcNow.AddDays(refreshTokenDays)
        };
        _db.RefreshTokens.Add(refreshToken);

        _db.AuditLogs.Add(new AuditLog
        {
            UserId = user.Id,
            Action = "Register",
            EntityType = "User",
            EntityId = user.Id
        });

        await _db.SaveChangesAsync();

        var accessToken = _jwtService.GenerateAccessToken(user);
        return new AuthResponse(accessToken, refreshTokenStr, _jwtService.GetAccessTokenExpiry(), MapToUserDto(user));
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == request.Email.ToLower());
        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid email or password.");

        if (!user.IsActive)
            throw new UnauthorizedAccessException("Account is deactivated.");

        user.LastLoginAt = DateTime.UtcNow;
        user.UpdatedAt = DateTime.UtcNow;

        var refreshTokenStr = _jwtService.GenerateRefreshToken();
        var refreshTokenDays = int.Parse(_configuration["Jwt:RefreshTokenExpiryDays"] ?? "30");
        var refreshToken = new RefreshToken
        {
            UserId = user.Id,
            Token = refreshTokenStr,
            ExpiresAt = DateTime.UtcNow.AddDays(refreshTokenDays)
        };
        _db.RefreshTokens.Add(refreshToken);

        _db.AuditLogs.Add(new AuditLog
        {
            UserId = user.Id,
            Action = "Login",
            EntityType = "User",
            EntityId = user.Id
        });

        await _db.SaveChangesAsync();

        var accessToken = _jwtService.GenerateAccessToken(user);
        return new AuthResponse(accessToken, refreshTokenStr, _jwtService.GetAccessTokenExpiry(), MapToUserDto(user));
    }

    public async Task<AuthResponse> RefreshAsync(string refreshTokenStr)
    {
        var token = await _db.RefreshTokens
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.Token == refreshTokenStr);

        if (token == null || !token.IsActive)
            throw new UnauthorizedAccessException("Invalid or expired refresh token.");

        if (!token.User.IsActive)
            throw new UnauthorizedAccessException("Account is deactivated.");

        token.RevokedAt = DateTime.UtcNow;

        var newRefreshTokenStr = _jwtService.GenerateRefreshToken();
        var refreshTokenDays = int.Parse(_configuration["Jwt:RefreshTokenExpiryDays"] ?? "30");
        var newRefreshToken = new RefreshToken
        {
            UserId = token.UserId,
            Token = newRefreshTokenStr,
            ExpiresAt = DateTime.UtcNow.AddDays(refreshTokenDays)
        };
        _db.RefreshTokens.Add(newRefreshToken);
        await _db.SaveChangesAsync();

        var accessToken = _jwtService.GenerateAccessToken(token.User);
        return new AuthResponse(accessToken, newRefreshTokenStr, _jwtService.GetAccessTokenExpiry(), MapToUserDto(token.User));
    }

    public async Task LogoutAsync(Guid userId, string refreshTokenStr)
    {
        var token = await _db.RefreshTokens.FirstOrDefaultAsync(r => r.Token == refreshTokenStr && r.UserId == userId);
        if (token != null)
        {
            token.RevokedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }
    }

    public static UserDto MapToUserDto(User user) =>
        new(user.Id, user.FirstName, user.LastName, user.Email, user.Role, user.Language, user.IsActive, user.CreatedAt, user.LastLoginAt);
}
