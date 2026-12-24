using UniCore.Application.Students;

namespace UniCore.Api.Endpoints;

public static class StudentEndpoints
{
    public static IEndpointRouteBuilder MapStudentEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/students")
            .WithTags("Students")
            .RequireAuthorization("Administrators");

        group.MapGet("/", async (
            IStudentService service,
            CancellationToken cancellationToken) =>
        {
            var students = await service.GetAllAsync(cancellationToken);
            return Results.Ok(students);
        })
        .WithName("GetStudents");

        group.MapGet("/{id:guid}", async (
            Guid id,
            IStudentService service,
            CancellationToken cancellationToken) =>
        {
            var student = await service.GetByIdAsync(
                id,
                cancellationToken);

            return student is null
                ? Results.NotFound()
                : Results.Ok(student);
        })
        .WithName("GetStudentById");

        group.MapPost("/", async (
            CreateStudentRequest request,
            IStudentService service,
            CancellationToken cancellationToken) =>
        {
            try
            {
                var student = await service.CreateAsync(
                    request,
                    cancellationToken);

                return Results.Created(
                    $"/api/students/{student.Id}",
                    student);
            }
            catch (StudentNumberAlreadyExistsException exception)
            {
                return Results.Conflict(new
                {
                    error = exception.Message
                });
            }
            catch (ArgumentException exception)
            {
                return Results.BadRequest(new
                {
                    error = exception.Message,
                    parameter = exception.ParamName
                });
            }
        })
        .WithName("CreateStudent");

        group.MapPut("/{id:guid}", async (
            Guid id,
            UpdateStudentRequest request,
            IStudentService service,
            CancellationToken cancellationToken) =>
        {
            try
            {
                var student = await service.UpdateAsync(
                    id, request, cancellationToken);

                return student is null
                    ? Results.NotFound()
                    : Results.Ok(student);
            }
            catch (StudentNumberAlreadyExistsException exception)
            {
                return Results.Conflict(new
                {
                    error = exception.Message
                });
            }
            catch (ArgumentException exception)
            {
                return Results.BadRequest(new
                {
                    error = exception.Message,
                    parameter = exception.ParamName
                });
            }
        })
        .WithName("UpdateStudent");

        group.MapDelete("/{id:guid}", async (
            Guid id,
            IStudentService service,
            CancellationToken cancellationToken) =>
        {
            var deleted = await service.DeleteAsync(
                id, cancellationToken);

            return deleted
                ? Results.NoContent()
                : Results.NotFound();
        })
        .WithName("DeleteStudent");

        group.MapStudentPhotoEndpoints();

        return endpoints;
    }
}
