using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using ShEC.UMS.Application.Authentication;
using ShEC.UMS.Infrastructure.Identity;

namespace ShEC.UMS.Api.Authentication;

public static class AuthenticationExtensions
{
    public static IServiceCollection AddUmsAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var section = configuration.GetSection(
            JwtOptions.SectionName);

        var jwt = section.Get<JwtOptions>()
            ?? throw new InvalidOperationException(
                "JWT configuration is missing.");

        byte[] key;

        try
        {
            key = Convert.FromBase64String(jwt.SigningKey);
        }
        catch (FormatException)
        {
            throw new InvalidOperationException(
                "JWT signing key must be valid Base64.");
        }

        if (key.Length < 32 ||
            string.IsNullOrWhiteSpace(jwt.Issuer) ||
            string.IsNullOrWhiteSpace(jwt.Audience) ||
            jwt.AccessTokenMinutes is < 1 or > 60 ||
            jwt.RefreshTokenDays is < 1 or > 30)
        {
            throw new InvalidOperationException(
                "Invalid JWT configuration.");
        }

        services.Configure<JwtOptions>(section);

        services.AddSingleton<JwtTokenService>();

        services.AddScoped<
            IAuthenticationService,
            AuthenticationService>();

        services.AddAuthentication(
            JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;

                options.TokenValidationParameters =
                    new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = jwt.Issuer,

                        ValidateAudience = true,
                        ValidAudience = jwt.Audience,

                        ValidateLifetime = true,
                        RequireExpirationTime = true,

                        ValidateIssuerSigningKey = true,
                        RequireSignedTokens = true,

                        IssuerSigningKey =
                            new SymmetricSecurityKey(key),

                        ValidAlgorithms =
                            new[] { SecurityAlgorithms.HmacSha256 },

                        ClockSkew = TimeSpan.FromSeconds(30),

                        NameClaimType = "name",
                        RoleClaimType = "role"
                    };

                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = async context =>
                    {
                        var subject = context.Principal?
                            .FindFirst("sub")?.Value;

                        if (!Guid.TryParse(subject, out _))
                        {
                            context.Fail("Invalid subject.");
                            return;
                        }

                        var manager = context.HttpContext
                            .RequestServices
                            .GetRequiredService<
                                UserManager<ApplicationUser>>();

                        var user = await manager.FindByIdAsync(
                            subject!);

                        if (user is null ||
                            !user.IsActive ||
                            await manager.IsLockedOutAsync(user))
                        {
                            context.Fail("Account unavailable.");
                            return;
                        }

                        var roles =
                            await manager.GetRolesAsync(user);

                        var identity =
                            context.Principal?.Identity
                            as System.Security.Claims.ClaimsIdentity;

                        if (identity is null)
                        {
                            context.Fail("Invalid identity.");
                            return;
                        }

                        foreach (var claim in
                            identity.FindAll("role").ToArray())
                        {
                            identity.RemoveClaim(claim);
                        }

                        foreach (var role in roles)
                        {
                            identity.AddClaim(
                                new System.Security.Claims.Claim(
                                    "role", role));
                        }
                    }
                };
            });

        services.AddAuthorization(options =>
        {
            options.AddPolicy(
                "Administrators",
                policy => policy.RequireRole(
                    SystemRoles.SuperAdmin,
                    SystemRoles.Admin));
        });

        return services;
    }
}