using UniCore.Application.Teachers;
using UniCore.Domain.Teachers;

namespace UniCore.Api.Endpoints;

public static class TeacherEndpoints
{
    public static void MapTeacherEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/teachers")
            .RequireAuthorization(policy => policy.RequireRole("SuperAdmin", "Admin"))
            .WithTags("Teacher Management");
        group.MapGet("/", async (ITeacherService service, CancellationToken ct)
            => await ExecuteAsync(async () => Results.Ok(await service.GetAllAsync(ct))));
        group.MapGet("/{id:guid}", async (Guid id, ITeacherService service, CancellationToken ct)
            => await ExecuteAsync(async () => Results.Ok(await service.GetByIdAsync(id, ct))));
        group.MapPost("/", async (TeacherData data, ITeacherService service, CancellationToken ct)
            => await ExecuteAsync(async () =>
            {
                var result = await service.CreateAsync(data, ct);
                return Results.Created($"/api/teachers/{result.Id}", result);
            }));
        group.MapPut("/{id:guid}", async (Guid id, TeacherData data, ITeacherService service, CancellationToken ct)
            => await ExecuteAsync(async () => Results.Ok(await service.UpdateAsync(id, data, ct))));
        group.MapGet("/{id:guid}/courses", async (Guid id, ITeacherService service, CancellationToken ct)
            => await ExecuteAsync(async () => Results.Ok(await service.GetAssignmentsAsync(id, ct))));
        group.MapPost("/{id:guid}/courses", async (Guid id, TeacherAssignmentRequest request,
            ITeacherService service, CancellationToken ct)
            => await ExecuteAsync(async () => Results.Json(await service.AssignAsync(id, request, ct),
                statusCode: StatusCodes.Status201Created)));
        group.MapDelete("/{id:guid}/courses/{assignmentId:guid}", async (Guid id, Guid assignmentId,
            ITeacherService service, CancellationToken ct)
            => await ExecuteAsync(async () =>
            {
                await service.RemoveAssignmentAsync(id, assignmentId, ct);
                return Results.NoContent();
            }));
    }

    private static async Task<IResult> ExecuteAsync(Func<Task<IResult>> action)
    {
        try { return await action(); }
        catch (ArgumentException ex) { return Results.BadRequest(new { message = ex.Message }); }
        catch (KeyNotFoundException ex) { return Results.NotFound(new { message = ex.Message }); }
        catch (TeacherConflictException ex) { return Results.Conflict(new { message = ex.Message }); }
    }
}
