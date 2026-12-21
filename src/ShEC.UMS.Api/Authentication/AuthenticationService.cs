using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ShEC.UMS.Application.Authentication;
using ShEC.UMS.Infrastructure.Identity;
using ShEC.UMS.Infrastructure.Persistence;

namespace ShEC.UMS.Api.Authentication;

public sealed class AuthenticationService(
    UserManager<ApplicationUser> userManager,
    ShECUmsDbContext db,
    JwtTokenService tokens)
    : IAuthenticationService
{
    public async Task<AuthenticationResponse?> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request is null ||
            string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Password) ||
            request.Email.Length > 256 ||
            request.Password.Length > 1024)
        {
            return null;
        }

        var email = request.Email.Trim();
        var normalizedEmail = userManager.NormalizeEmail(email);

        await using var transaction =
            await db.Database.BeginTransactionAsync(cancellationToken);

        await AcquireLockAsync(
            $"login:{normalizedEmail}", cancellationToken);

        var user = await userManager.FindByEmailAsync(email);

        if (user is null ||
            !user.IsActive ||
            user.TwoFactorEnabled ||
            await userManager.IsLockedOutAsync(user))
        {
            return null;
        }

        if (!await userManager.CheckPasswordAsync(
                user, request.Password))
        {
            if (userManager.SupportsUserLockout)
            {
                var failed = await userManager.AccessFailedAsync(user);

                if (!failed.Succeeded)
                {
                    return null;
                }
            }

            await transaction.CommitAsync(cancellationToken);
            return null;
        }

        if (userManager.SupportsUserLockout)
        {
            var reset = await userManager
                .ResetAccessFailedCountAsync(user);

            if (!reset.Succeeded)
            {
                return null;
            }
        }

        var response = await CreateSessionAsync(
            user, Guid.NewGuid());

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return response;
    }

    public async Task<AuthenticationResponse?> RefreshAsync(
        RefreshTokenRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request is null || !IsValidToken(request.RefreshToken))
        {
            return null;
        }

        var hash = JwtTokenService.HashRefreshToken(
            request.RefreshToken);

        var reference = await db.RefreshTokens
            .AsNoTracking()
            .Where(token => token.TokenHash == hash)
            .Select(token => new
            {
                token.UserId,
                token.FamilyId
            })
            .SingleOrDefaultAsync(cancellationToken);

        if (reference is null)
        {
            return null;
        }

        await using var transaction =
            await db.Database.BeginTransactionAsync(cancellationToken);

        await AcquireLockAsync(
            $"session:{reference.FamilyId:D}", cancellationToken);

        var current = await db.RefreshTokens
            .Include(token => token.User)
            .SingleOrDefaultAsync(
                token => token.TokenHash == hash,
                cancellationToken);

        if (current is null)
        {
            return null;
        }

        if (current.RevokedAtUtc is not null)
        {
            await RevokeFamilyAsync(
                current.UserId,
                current.FamilyId,
                cancellationToken);

            await transaction.CommitAsync(cancellationToken);
            return null;
        }

        if (!current.IsActive ||
            !current.User.IsActive ||
            current.User.TwoFactorEnabled ||
            await userManager.IsLockedOutAsync(current.User))
        {
            return null;
        }

        var response = await CreateSessionAsync(
            current.User,
            current.FamilyId,
            current.ExpiresAtUtc);

        current.RevokedAtUtc = DateTimeOffset.UtcNow;

        current.ReplacedByTokenHash =
            JwtTokenService.HashRefreshToken(response.RefreshToken);

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return response;
    }

    public async Task LogoutAsync(
        Guid userId,
        LogoutRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request is null || !IsValidToken(request.RefreshToken))
        {
            return;
        }

        var hash = JwtTokenService.HashRefreshToken(
            request.RefreshToken);

        var current = await db.RefreshTokens
            .AsNoTracking()
            .SingleOrDefaultAsync(
                token => token.UserId == userId &&
                         token.TokenHash == hash,
                cancellationToken);

        if (current is null)
        {
            return;
        }

        await using var transaction =
            await db.Database.BeginTransactionAsync(cancellationToken);

        await AcquireLockAsync(
            $"session:{current.FamilyId:D}", cancellationToken);

        await RevokeFamilyAsync(
            userId,
            current.FamilyId,
            cancellationToken);

        await transaction.CommitAsync(cancellationToken);
    }

    private async Task AcquireLockAsync(
        string key,
        CancellationToken cancellationToken)
    {
        await db.Database.ExecuteSqlInterpolatedAsync(
            $"SELECT pg_advisory_xact_lock(hashtextextended({key}, 0))",
            cancellationToken);
    }

    private async Task RevokeFamilyAsync(
        Guid userId,
        Guid familyId,
        CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;

        await db.RefreshTokens
            .Where(token =>
                token.UserId == userId &&
                token.FamilyId == familyId &&
                token.RevokedAtUtc == null)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(
                    token => token.RevokedAtUtc,
                    (DateTimeOffset?)now),
                cancellationToken);
    }

    private async Task<AuthenticationResponse>
        CreateSessionAsync(
            ApplicationUser user,
            Guid familyId,
            DateTimeOffset? familyExpiry = null)
    {
        var roles = await userManager.GetRolesAsync(user);

        var authenticatedUser = new AuthenticatedUser(
            user.Id,
            user.Email ?? string.Empty,
            user.DisplayName,
            roles.ToArray());

        var access = tokens.CreateAccessToken(
            authenticatedUser);

        var refresh = tokens.CreateRefreshToken();

        var refreshExpiry =
            familyExpiry ?? tokens.GetRefreshTokenExpiry();

        db.RefreshTokens.Add(new RefreshToken
        {
            UserId = user.Id,
            FamilyId = familyId,
            TokenHash =
                JwtTokenService.HashRefreshToken(refresh),
            ExpiresAtUtc = refreshExpiry
        });

        return new AuthenticationResponse(
            access.Token,
            refresh,
            access.ExpiresAtUtc,
            refreshExpiry,
            authenticatedUser);
    }

    private static bool IsValidToken(string? token)
    {
        return !string.IsNullOrWhiteSpace(token) &&
               token.Length == 86;
    }
}