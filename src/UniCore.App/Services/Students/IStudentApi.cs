using UniCore.App.Models.Students;

namespace UniCore.App.Services.Students;

public interface IStudentApi
{
    Task<IReadOnlyList<StudentResponse>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<StudentResponse> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<StudentResponse> CreateAsync(
        CreateStudentRequest request,
        CancellationToken cancellationToken = default);

    Task<StudentResponse> UpdateAsync(
        Guid id,
        UpdateStudentRequest request,
        CancellationToken cancellationToken = default);
}