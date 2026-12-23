using System.Security.Claims;
using UniCore.Application.Authentication;
using UniCore.Application.Dashboard;

namespace UniCore.Api.Endpoints;

public static class DashboardEndpoints
{
    public static IEndpointRouteBuilder MapDashboardEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/dashboard")
            .WithTags("Dashboard")
            .RequireAuthorization("Administrators");

        group.MapGet("/summary", GetSummaryAsync)
            .WithName("GetDashboardSummary")
            .Produces<DashboardSummary>()
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status403Forbidden);

        return endpoints;
    }

    private static async Task<IResult> GetSummaryAsync(
        ClaimsPrincipal user,
        HttpContext context,
        IDashboardQueryService dashboard,
        CancellationToken cancellationToken)
    {
        context.Response.Headers["Cache-Control"] = "no-store";

        var summary = await dashboard.GetSummaryAsync(
            user.IsInRole(SystemRoles.SuperAdmin),
            cancellationToken);

        return Results.Ok(summary);
    }
}
