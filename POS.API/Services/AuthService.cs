using Microsoft.Data.SqlClient;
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
        var normalizedEmail = request.Email.Trim().ToUpperInvariant();
        var user = await _db.Users
            .Include(candidate => candidate.UserRole)
            .ThenInclude(userRole => userRole!.Role)
            .FirstOrDefaultAsync(
                candidate => candidate.NormalizedEmail == normalizedEmail,
                cancellationToken);

        if (user is null || !user.IsActive ||
            new PasswordHasher<User>().VerifyHashedPassword(
                user,
                user.PasswordHash,
                request.Password) == PasswordVerificationResult.Failed)
        {
            return Result<LoginResponseDto>.ValidationError(
                "The email or password is incorrect.");
        }

        var roleName = user.UserRole?.Role.Name;
        if (roleName is null)
        {
            return Result<LoginResponseDto>.ValidationError("No role is assigned to this account.");
        }

        var refreshToken = _tokenService.CreateRefreshToken();
        user.RefreshTokenHash = _tokenService.HashRefreshToken(refreshToken);
        user.RefreshTokenExpiresAtUtc = DateTime.UtcNow.AddDays(1);
        await _db.SaveChangesAsync(cancellationToken);

        var response = _tokenService.CreateTokenResponse(user, roleName, refreshToken);
        return Result<LoginResponseDto>.Success(response, "Login successful.");
    }

    public Task<Result<bool>> RegisterAsync(RegisterRequestDto request, CancellationToken cancellationToken) =>
        CreateUserAsync(request.Email, request.Password, BusinessAccess.Admin, new Business
        {
            Name = request.BusinessName.Trim(),
            Address = request.Address.Trim(),
            PhoneNumber = request.PhoneNumber.Trim()
        }, cancellationToken);

    public async Task<Result<List<AccountResponseDto>>> GetAccountsAsync(CancellationToken cancellationToken)
    {
        var accounts = await _db.Users.AsNoTracking()
            .Where(user => _db.CurrentBusinessId > 0 && user.BusinessId == _db.CurrentBusinessId)
            .OrderBy(user => user.Email)
            .Select(user => new AccountResponseDto
            {
                Email = user.Email,
                Role = user.UserRole == null ? string.Empty : user.UserRole.Role.Name
            })
            .ToListAsync(cancellationToken);

        return Result<List<AccountResponseDto>>.Success(accounts, "Accounts retrieved.");
    }

    public Task<Result<bool>> CreateAccountAsync(CreateAccountRequestDto request, CancellationToken cancellationToken)
    {
        if (_db.CurrentBusinessId <= 0 || request.Role is not (BusinessAccess.Admin or BusinessAccess.Cashier))
        {
            return Task.FromResult(Result<bool>.ValidationError("Select a valid account role."));
        }

        return CreateUserAsync(request.Email, request.Password, request.Role, null, cancellationToken);
    }

    private async Task<Result<bool>> CreateUserAsync(
        string email, string password, string roleName, Business? newBusiness, CancellationToken cancellationToken)
    {
        email = email.Trim();
        var normalizedEmail = email.ToUpperInvariant();
        for (var attempt = 0; attempt < 2; attempt++)
        {
            if (await _db.Users.AnyAsync(user => user.NormalizedEmail == normalizedEmail, cancellationToken))
            {
                return Result<bool>.ConflictError("That email is already in use.");
            }

            var role = await _db.Roles.FirstOrDefaultAsync(item => item.Name == roleName, cancellationToken);
            var user = new User { Email = email, NormalizedEmail = normalizedEmail };
            if (newBusiness is null)
            {
                user.BusinessId = _db.CurrentBusinessId;
            }
            else
            {
                user.Business = newBusiness;
            }

            user.PasswordHash = new PasswordHasher<User>().HashPassword(user, password);
            user.UserRole = new UserRole { Role = role ?? new Role { Name = roleName } };
            _db.Users.Add(user);

            try
            {
                await _db.SaveChangesAsync(cancellationToken);
                return Result<bool>.Success(true, "Account created.");
            }
            catch (DbUpdateException exception) when (exception.InnerException is SqlException { Number: 2601 or 2627 })
            {
                _db.ChangeTracker.Clear();
                if (await _db.Users.AnyAsync(item => item.NormalizedEmail == normalizedEmail, cancellationToken))
                {
                    return Result<bool>.ConflictError("That email is already in use.");
                }

                // A concurrent registration may have created the shared role.
            }
        }

        return Result<bool>.ConflictError("Account setup changed during registration. Please try again.");
    }

    public async Task<Result<LoginResponseDto>> RefreshTokensAsync(
        RefreshTokenRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var refreshTokenHash = _tokenService.HashRefreshToken(request.RefreshToken);
        var user = await _db.Users
            .Include(candidate => candidate.UserRole)
            .ThenInclude(userRole => userRole!.Role)
            .FirstOrDefaultAsync(
                candidate => candidate.RefreshTokenHash == refreshTokenHash &&
                             candidate.RefreshTokenExpiresAtUtc > DateTime.UtcNow &&
                             candidate.IsActive,
                cancellationToken);

        if (user is null)
        {
            return Result<LoginResponseDto>.ValidationError("The refresh token is invalid or expired.");
        }

        var roleName = user.UserRole?.Role.Name;
        if (roleName is null)
        {
            return Result<LoginResponseDto>.ValidationError("No role is assigned to this account.");
        }

        var newRefreshToken = _tokenService.CreateRefreshToken();
        var response = _tokenService.CreateTokenResponse(user, roleName, newRefreshToken);
        var newTokenHash = _tokenService.HashRefreshToken(newRefreshToken);
        var now = DateTime.UtcNow;
        var updated = await _db.Users
            .Where(candidate => candidate.Id == user.Id &&
                                candidate.RefreshTokenHash == refreshTokenHash &&
                                candidate.RefreshTokenExpiresAtUtc > now &&
                                candidate.IsActive)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(candidate => candidate.RefreshTokenHash, newTokenHash)
                .SetProperty(candidate => candidate.RefreshTokenExpiresAtUtc, now.AddDays(1)),
                cancellationToken);

        if (updated == 0)
        {
            return Result<LoginResponseDto>.ValidationError("The refresh token is invalid or expired.");
        }

        return Result<LoginResponseDto>.Success(response, "Tokens refreshed successfully.");
    }
}
