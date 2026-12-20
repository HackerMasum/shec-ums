namespace ShEC.UMS.Application.Students;

public interface IStudentService
{
    Task<IReadOnlyList<StudentResponse>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<StudentResponse?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<StudentResponse?> UpdateAsync(
        Guid id,
        UpdateStudentRequest request,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<StudentResponse> CreateAsync(
        CreateStudentRequest request,
        CancellationToken cancellationToken = default);
}
