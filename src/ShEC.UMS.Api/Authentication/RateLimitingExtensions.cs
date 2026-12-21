using System.Globalization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace ShEC.UMS.Api.Authentication;

internal static class RateLimitingExtensions
{
    public const string AuthenticationPolicy = "Authentication";

    public static IServiceCollection AddUmsRateLimiting(
        this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode =
                StatusCodes.Status429TooManyRequests;

            options.AddPolicy(AuthenticationPolicy, context =>
            {
                var address = context.Connection.RemoteIpAddress;

                if (address?.IsIPv4MappedToIPv6 == true)
                {
                    address = address.MapToIPv4();
                }

                var key = address?.ToString() ?? "unknown";

                return RateLimitPartition.GetFixedWindowLimiter(
                    key,
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 30,
                        Window = TimeSpan.FromMinutes(1),
                        QueueLimit = 0,
                        AutoReplenishment = true
                    });
            });

            options.OnRejected = async (context, cancellationToken) =>
            {
                if (context.Lease.TryGetMetadata(
                        MetadataName.RetryAfter, out var retryAfter))
                {
                    context.HttpContext.Response.Headers["Retry-After"] =
                        Math.Ceiling(retryAfter.TotalSeconds)
                            .ToString(CultureInfo.InvariantCulture);
                }

                context.HttpContext.Response.Headers.CacheControl =
                    "no-store";

                await context.HttpContext.Response.WriteAsJsonAsync(
                    new
                    {
                        message = "Too many requests. Please try again later."
                    },
                    cancellationToken);
            };
        });

        return services;
    }
}
