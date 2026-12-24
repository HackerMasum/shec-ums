using UniCore.App.Models.Students;

namespace UniCore.App.Services.Students;

public interface IStudentPhotoApi
{
    Task<StudentPhotoResponse?> GetAsync(
        Guid studentId,
        CancellationToken cancellationToken = default);

    Task<StudentPhotoResponse> UploadAsync(
        Guid studentId,
        StudentPhotoRequest request,
        CancellationToken cancellationToken = default);

    Task RemoveAsync(
        Guid studentId,
        CancellationToken cancellationToken = default);
}
