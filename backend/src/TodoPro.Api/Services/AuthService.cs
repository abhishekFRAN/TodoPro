using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Driver;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TodoPro.Api.DTOs;
using TodoPro.Api.Models;

namespace TodoPro.Api.Services;

public class AuthService
{
    private readonly IMongoCollection<AppUser> _users;
    // private readonly IConfiguration _configuration;
    private readonly PasswordHasher<AppUser> _passwordHasher;
    private readonly TokenService _tokenService;
    private readonly RefreshTokenService _refreshTokenService;

    public AuthService(
        IMongoDatabase database,
        PasswordHasher<AppUser> passwordHasher,
        TokenService tokenService,
        RefreshTokenService refreshTokenService)
    {
        _users = database.GetCollection<AppUser>("Users");
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _refreshTokenService = refreshTokenService;

        // Ensure email addresses are unique.
        var index = new CreateIndexModel<AppUser>(
            Builders<AppUser>.IndexKeys.Ascending(x => x.Email),
            new CreateIndexOptions { Unique = true }
        );

        _users.Indexes.CreateOne(index);
    }

    public async Task<IssuedSession> RegisterAsync(
    RegisterRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var existingUser = await _users
            .Find(x => x.Email == email)
            .FirstOrDefaultAsync();

        if (existingUser is not null)
            throw new InvalidOperationException(
                "An account with this email already exists.");

        var user = new AppUser
        {
            Name = request.Name.Trim(),
            Email = email,
            Role = "USER",
            IsActive = true
        };

        user.PasswordHash = _passwordHasher.HashPassword(
            user,
            request.Password
        );

        await _users.InsertOneAsync(user);

        return await CreateSessionAsync(user);
    }
    public async Task<IssuedSession> LoginAsync(LoginRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var user = await _users
            .Find(x => x.Email == email)
            .FirstOrDefaultAsync();

        if (user is null)
            throw new UnauthorizedAccessException(
                "Invalid email or password.");

        var result = _passwordHasher.VerifyHashedPassword(
            user,
            user.PasswordHash,
            request.Password
        );

        if (result == PasswordVerificationResult.Failed)
            throw new UnauthorizedAccessException(
                "Invalid email or password.");

        if (!user.IsActive)
            throw new UnauthorizedAccessException(
                "Your account has been deactivated.");

        if (result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = _passwordHasher.HashPassword(
                user,
                request.Password
            );

            await _users.ReplaceOneAsync(x => x.Id == user.Id, user);
        }

        return await CreateSessionAsync(user);
    }

    private async Task<IssuedSession> CreateSessionAsync(
    AppUser user,
    string? familyId = null)
    {
        var refreshToken = _tokenService.GenerateRefreshToken();

        var accessExpiry = _tokenService.GetAccessTokenExpiry();

        var refreshExpiry = _tokenService.GetRefreshTokenExpiry();

        var family = familyId ?? Guid.NewGuid().ToString("N");

        await _refreshTokenService.CreateAsync(new RefreshToken
        {
            UserId = user.Id!,
            TokenHash = _tokenService.HashRefreshToken(refreshToken),
            FamilyId = family,
            ExpiresAtUtc = refreshExpiry
        });

        return new IssuedSession
        {
            User = new AuthResponse
            {
                UserId = user.Id!,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role
            },

            AccessToken = _tokenService.GenerateAccessToken(user),

            RefreshToken = refreshToken,

            AccessTokenExpiresAt = accessExpiry,

            RefreshTokenExpiresAt = refreshExpiry
        };
    }


    public async Task<IssuedSession> RefreshAsync(string rawToken)
    {
        var hash = _tokenService.HashRefreshToken(rawToken);

        var stored = await _refreshTokenService.FindAsync(hash);

        if (stored is null)
            throw new UnauthorizedAccessException(
                "Invalid refresh token."
            );

        if (stored.RevokedAtUtc is not null)
        {
            await _refreshTokenService.RevokeFamilyAsync(
                stored.FamilyId
            );

            throw new UnauthorizedAccessException(
                "Refresh token reuse detected. Please login again."
            );
        }

        if (stored.ExpiresAtUtc <= DateTime.UtcNow)
            throw new UnauthorizedAccessException(
                "Refresh token expired."
            );

        var user = await _users
            .Find(x => x.Id == stored.UserId)
            .FirstOrDefaultAsync();

        if (user is null || !user.IsActive)
        {
            await _refreshTokenService.RevokeFamilyAsync(
                stored.FamilyId
            );

            throw new UnauthorizedAccessException(
                "Account unavailable."
            );
        }

        var newRawToken = _tokenService.GenerateRefreshToken();

        var replacementHash =
            _tokenService.HashRefreshToken(newRawToken);

        var replacement = new RefreshToken
        {
            UserId = user.Id!,
            TokenHash = replacementHash,
            FamilyId = stored.FamilyId,
            ExpiresAtUtc = _tokenService.GetRefreshTokenExpiry()
        };

        var rotated = await _refreshTokenService.RotateAsync(
            hash,
            replacement
        );

        if (!rotated)
            throw new UnauthorizedAccessException(
                "Refresh failed. Please login again."
            );

        return new IssuedSession
        {
            User = new AuthResponse
            {
                UserId = user.Id!,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role
            },

            AccessToken = _tokenService.GenerateAccessToken(user),

            RefreshToken = newRawToken,

            AccessTokenExpiresAt =
                _tokenService.GetAccessTokenExpiry(),

            RefreshTokenExpiresAt = replacement.ExpiresAtUtc
        };
    }
    public async Task LogoutAsync(string rawToken)
    {
        var hash = _tokenService.HashRefreshToken(rawToken);

        var stored = await _refreshTokenService.FindAsync(hash);

        if (stored is not null)
        {
            await _refreshTokenService.RevokeFamilyAsync(
                stored.FamilyId
            );
        }
    }

    public async Task<AuthResponse?> GetCurrentUserAsync(string userId)
    {
        var user = await _users
            .Find(x => x.Id == userId)
            .FirstOrDefaultAsync();

        if (user is null || !user.IsActive)
            return null;

        return new AuthResponse
        {
            UserId = user.Id!,
            Name = user.Name,
            Email = user.Email,
            Role = user.Role
        };
    }

}
