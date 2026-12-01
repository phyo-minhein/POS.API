using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using POS.Data;
using POS.API.Dtos.Auth;
using POS.Models;

namespace POS.API.Services;

public class AuthService
{
    private readonly AppDbContext _db;
    private readonly TokenService _tokenService;

    public AuthService(
        AppDbContext db,
        TokenService tokenService)
    {
        _db = db;
        _tokenService = tokenService;
    }

    public async Task<Result<LoginResponseDto>> LoginAsync(
        LoginRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var normalizedUserName = request.UserName.Trim().ToUpperInvariant();
        var user = await _db.Users
            .FirstOrDefaultAsync(
                candidate => candidate.NormalizedUserName == normalizedUserName,
                cancellationToken);

        if (user is null || !user.IsActive ||
            new PasswordHasher<User>().VerifyHashedPassword(
                user,
                user.PasswordHash,
                request.Password) == PasswordVerificationResult.Failed)
        {
            return Result<LoginResponseDto>.ValidationError(
                "The username or password is incorrect.");
        }

        var roles = await _db.UserRoles
            .Where(userRole => userRole.UserId == user.Id)
            .Select(userRole => userRole.Role.Name)
            .ToListAsync(cancellationToken);
        var refreshToken = _tokenService.CreateRefreshToken();
        user.RefreshTokenHash = _tokenService.HashRefreshToken(refreshToken);
        user.RefreshTokenExpiresAtUtc = DateTime.UtcNow.AddDays(1);
        await _db.SaveChangesAsync(cancellationToken);

        var response = _tokenService.CreateTokenResponse(user, roles, refreshToken);
        return Result<LoginResponseDto>.Success(response, "Login successful.");
    }

    public async Task<Result<LoginResponseDto>> RefreshTokensAsync(
        RefreshTokenRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var refreshTokenHash = _tokenService.HashRefreshToken(request.RefreshToken);
        var user = await _db.Users.FirstOrDefaultAsync(
            candidate => candidate.RefreshTokenHash == refreshTokenHash &&
                         candidate.RefreshTokenExpiresAtUtc > DateTime.UtcNow &&
                         candidate.IsActive,
            cancellationToken);

        if (user is null)
        {
            return Result<LoginResponseDto>.ValidationError("The refresh token is invalid or expired.");
        }

        var roles = await _db.UserRoles
            .Where(userRole => userRole.UserId == user.Id)
            .Select(userRole => userRole.Role.Name)
            .ToListAsync(cancellationToken);
        var newRefreshToken = _tokenService.CreateRefreshToken();
        user.RefreshTokenHash = _tokenService.HashRefreshToken(newRefreshToken);
        user.RefreshTokenExpiresAtUtc = DateTime.UtcNow.AddDays(1);
        await _db.SaveChangesAsync(cancellationToken);

        var response = _tokenService.CreateTokenResponse(user, roles, newRefreshToken);
        return Result<LoginResponseDto>.Success(response, "Tokens refreshed successfully.");
    }
}
