using UniCore.Domain.Teachers;

namespace UniCore.Application.Teachers;

public sealed record TeacherResponse(Guid Id, TeacherData Data, string DepartmentCode,
    string DepartmentName, int AssignedCourseCount, DateTimeOffset CreatedAtUtc, DateTimeOffset UpdatedAtUtc);

public sealed record TeacherAssignmentRequest(Guid CourseId);
public sealed record TeacherAssignmentResponse(Guid Id, Guid TeacherId, Guid CourseId,
    string CourseCode, string CourseName, decimal Credits, string CourseType, bool CourseIsActive, DateTimeOffset AssignedAtUtc);

public sealed class TeacherConflictException(string message) : Exception(message) { }

public interface ITeacherService
{
    Task<IReadOnlyList<TeacherResponse>> GetAllAsync(CancellationToken ct);
    Task<TeacherResponse> GetByIdAsync(Guid id, CancellationToken ct);
    Task<TeacherResponse> CreateAsync(TeacherData data, CancellationToken ct);
    Task<TeacherResponse> UpdateAsync(Guid id, TeacherData data, CancellationToken ct);
    Task<IReadOnlyList<TeacherAssignmentResponse>> GetAssignmentsAsync(Guid id, CancellationToken ct);
    Task<TeacherAssignmentResponse> AssignAsync(Guid id, TeacherAssignmentRequest request, CancellationToken ct);
    Task RemoveAssignmentAsync(Guid id, Guid assignmentId, CancellationToken ct);
}
