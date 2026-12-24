using System.Net;
using UniCore.App.Models.Students;
using UniCore.App.Services.Api;

namespace UniCore.App.Services.Students;

public sealed class StudentPhotoApi(
    IAuthenticatedApiClient client) : IStudentPhotoApi
{
    private static string Endpoint(Guid studentId)
        => $"api/students/{studentId}/photo";

    public async Task<StudentPhotoResponse?> GetAsync(
        Guid studentId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await client.GetAsync<StudentPhotoResponse>(
                Endpoint(studentId),
                cancellationToken);
        }
        catch (ApiException exception)
            when (exception.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }
    }

    public Task<StudentPhotoResponse> UploadAsync(
        Guid studentId,
        StudentPhotoRequest request,
        CancellationToken cancellationToken = default)
        => client.PutAsync<StudentPhotoResponse>(
            Endpoint(studentId),
            request,
            cancellationToken);

    public Task RemoveAsync(
        Guid studentId,
        CancellationToken cancellationToken = default)
        => client.DeleteAsync(
            Endpoint(studentId),
            cancellationToken);
}
