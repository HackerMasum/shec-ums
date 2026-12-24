using UniCore.Domain.Academic;

namespace UniCore.Application.Academic;

public sealed record AcademicResponse(Guid Id, AcademicData Data);
public sealed class AcademicConflictException(string message) : Exception(message) { }

public interface IAcademicService
{
    Task<IReadOnlyList<AcademicResponse>> GetAllAsync(string kind, CancellationToken ct);
    Task<AcademicResponse> CreateAsync(string kind, AcademicData data, CancellationToken ct);
    Task<AcademicResponse> UpdateAsync(string kind, Guid id, AcademicData data, CancellationToken ct);
}
