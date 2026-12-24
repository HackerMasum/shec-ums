using UniCore.Application.Academic;
using UniCore.Domain.Academic;

namespace UniCore.Api.Endpoints;

public static class AcademicEndpoints
{
    public static void MapAcademicEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/academic")
            .RequireAuthorization(policy => policy.RequireRole("SuperAdmin", "Admin"))
            .WithTags("Academic Management");

        group.MapGet("/{kind}", async (string kind, IAcademicService service, CancellationToken ct)
            => await ExecuteAsync(async () => Results.Ok(await service.GetAllAsync(kind, ct))));

        group.MapPost("/{kind}", async (string kind, AcademicData data,
            IAcademicService service, CancellationToken ct)
            => await ExecuteAsync(async () =>
            {
                var result = await service.CreateAsync(kind, data, ct);
                return Results.Json(result, statusCode: StatusCodes.Status201Created);
            }));

        group.MapPut("/{kind}/{id:guid}", async (string kind, Guid id, AcademicData data,
            IAcademicService service, CancellationToken ct)
            => await ExecuteAsync(async () => Results.Ok(await service.UpdateAsync(kind, id, data, ct))));
    }

    private static async Task<IResult> ExecuteAsync(Func<Task<IResult>> operation)
    {
        try { return await operation(); }
        catch (ArgumentException ex) { return Results.BadRequest(new { message = ex.Message }); }
        catch (KeyNotFoundException ex) { return Results.NotFound(new { message = ex.Message }); }
        catch (AcademicConflictException ex) { return Results.Conflict(new { message = ex.Message }); }
    }
}
