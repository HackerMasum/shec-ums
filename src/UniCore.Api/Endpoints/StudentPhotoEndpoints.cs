using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniCore.Application.Students;
using UniCore.Domain.Students;
using UniCore.Infrastructure.Persistence;

namespace UniCore.Api.Endpoints;

public static class StudentPhotoEndpoints
{
    public static void MapStudentPhotoEndpoints(
        this RouteGroupBuilder group)
    {
        group.MapGet("/{id:guid}/photo", async (
            Guid id,
            UniCoreDbContext db,
            HttpContext context,
            CancellationToken cancellationToken) =>
        {
            context.Response.Headers.CacheControl = "no-store";

            var photo = await db.StudentPhotos
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    item => item.StudentId == id,
                    cancellationToken);

            return photo is null
                ? Results.NotFound()
                : Results.Ok(Map(photo));
        })
        .WithName("GetStudentPhoto");

        group.MapPut("/{id:guid}/photo", async (
            Guid id,
            StudentPhotoRequest request,
            UniCoreDbContext db,
            HttpContext context,
            CancellationToken cancellationToken) =>
        {
            context.Response.Headers.CacheControl = "no-store";

            if (!await db.Students.AnyAsync(
                    student => student.Id == id,
                    cancellationToken))
            {
                return Results.NotFound();
            }

            try
            {
                var photo = await db.StudentPhotos
                    .FirstOrDefaultAsync(
                        item => item.StudentId == id,
                        cancellationToken);

                if (photo is null)
                {
                    photo = StudentPhoto.Create(
                        id,
                        request.ImageData,
                        request.ContentType);

                    db.StudentPhotos.Add(photo);
                }
                else
                {
                    photo.Replace(
                        request.ImageData,
                        request.ContentType);
                }

                await db.SaveChangesAsync(cancellationToken);

                return Results.Ok(Map(photo));
            }
            catch (ArgumentException exception)
            {
                return Results.BadRequest(new
                {
                    error = exception.Message
                });
            }
        })
        .WithMetadata(
            new RequestSizeLimitAttribute(3 * 1024 * 1024))
        .WithName("SaveStudentPhoto");

        group.MapDelete("/{id:guid}/photo", async (
            Guid id,
            UniCoreDbContext db,
            CancellationToken cancellationToken) =>
        {
            var photo = await db.StudentPhotos
                .FirstOrDefaultAsync(
                    item => item.StudentId == id,
                    cancellationToken);

            if (photo is null)
                return Results.NotFound();

            db.StudentPhotos.Remove(photo);

            await db.SaveChangesAsync(cancellationToken);

            return Results.NoContent();
        })
        .WithName("RemoveStudentPhoto");
    }

    private static StudentPhotoResponse Map(
        StudentPhoto photo)
    {
        return new StudentPhotoResponse(
            photo.StudentId,
            photo.ImageData,
            photo.ContentType,
            photo.SizeBytes,
            photo.UpdatedAtUtc);
    }
}
