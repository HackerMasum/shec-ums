using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using ShEC.UMS.Application.Authentication;
using ShEC.UMS.Infrastructure.Identity;

namespace ShEC.UMS.Api.Endpoints;

public static class AuthenticationEndpoints
{
    public static IEndpointRouteBuilder
        MapAuthenticationEndpoints(
            this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/auth")
            .WithTags("Authentication");

        group.MapPost("/login", LoginAsync)
            .AllowAnonymous()
            .RequireRateLimiting("Authentication");

        group.MapPost("/refresh", RefreshAsync)
            .AllowAnonymous()
            .RequireRateLimiting("Authentication");

        group.MapPost("/logout", LogoutAsync)
            .RequireAuthorization();

        group.MapGet("/me", GetMeAsync)
            .RequireAuthorization();

        return endpoints;
    }

    private static async Task<IResult> LoginAsync(
        LoginRequest request,
        IAuthenticationService service,
        HttpContext context,
        CancellationToken cancellationToken)
    {
        context.Response.Headers.CacheControl = "no-store";

        var response = await service.LoginAsync(
            request, cancellationToken);

        return response is null
            ? Results.Unauthorized()
            : Results.Ok(response);
    }

    private static async Task<IResult> RefreshAsync(
        RefreshTokenRequest request,
        IAuthenticationService service,
        HttpContext context,
        CancellationToken cancellationToken)
    {
        context.Response.Headers.CacheControl = "no-store";

        var response = await service.RefreshAsync(
            request, cancellationToken);

        return response is null
            ? Results.Unauthorized()
            : Results.Ok(response);
    }

    private static async Task<IResult> LogoutAsync(
        LogoutRequest request,
        ClaimsPrincipal principal,
        IAuthenticationService service,
        CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(
            principal.FindFirst("sub")?.Value,
            out var userId))
        {
            return Results.Unauthorized();
        }

        await service.LogoutAsync(
            userId, request, cancellationToken);

        return Results.NoContent();
    }

    private static async Task<IResult> GetMeAsync(
        ClaimsPrincipal principal,
        UserManager<ApplicationUser> manager,
        HttpContext context)
    {
        context.Response.Headers.CacheControl = "no-store";

        var subject = principal.FindFirst("sub")?.Value;

        if (subject is null)
            return Results.Unauthorized();

        var user = await manager.FindByIdAsync(subject);

        if (user is null || !user.IsActive)
            return Results.Unauthorized();

        var roles = await manager.GetRolesAsync(user);

        return Results.Ok(new AuthenticatedUser(
            user.Id,
            user.Email ?? string.Empty,
            user.DisplayName,
            roles.ToArray()));
    }
}
