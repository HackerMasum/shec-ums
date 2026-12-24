using UniCore.Domain.Students;

namespace UniCore.Application.Students;

public sealed class StudentService(
    IStudentRepository studentRepository) : IStudentService
{
    public async Task<IReadOnlyList<StudentResponse>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var students = await studentRepository.GetAllAsync(
            cancellationToken);

        return students.Select(Map).ToArray();
    }

    public async Task<StudentResponse?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var student = await studentRepository.GetByIdAsync(
            id, cancellationToken);

        return student is null ? null : Map(student);
    }

    public async Task<StudentResponse> CreateAsync(
        CreateStudentRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var student = Student.Create(
            request.StudentNumber,
            request.FirstName,
            request.LastName);

        if (await studentRepository.StudentNumberExistsAsync(
            student.StudentNumber, cancellationToken))
        {
            throw new StudentNumberAlreadyExistsException(
                student.StudentNumber);
        }

        if (request.Profile is not null)
            student.UpdateProfile(request.Profile);

        await studentRepository.AddAsync(student, cancellationToken);

        return Map(student);
    }

    public async Task<StudentResponse?> UpdateAsync(
        Guid id,
        UpdateStudentRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var student = await studentRepository.GetByIdAsync(
            id, cancellationToken);

        if (student is null)
            return null;

        var validated = Student.Create(
            request.StudentNumber,
            request.FirstName,
            request.LastName);

        if (student.StudentNumber != validated.StudentNumber
            && await studentRepository.StudentNumberExistsAsync(
                validated.StudentNumber, cancellationToken))
        {
            throw new StudentNumberAlreadyExistsException(
                validated.StudentNumber);
        }

        if (request.Profile is not null)
        {
            // Validate before modifying the tracked entity.
            validated.UpdateProfile(request.Profile);
        }

        student.Update(
            validated.StudentNumber,
            validated.FirstName,
            validated.LastName);

        if (request.Profile is not null)
            student.UpdateProfile(validated.GetProfile());

        await studentRepository.UpdateAsync(student, cancellationToken);

        return Map(student);
    }

    public async Task<bool> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var student = await studentRepository.GetByIdAsync(
            id, cancellationToken);

        if (student is null)
            return false;

        await studentRepository.DeleteAsync(
            student, cancellationToken);

        return true;
    }

    private static StudentResponse Map(Student student)
    {
        return new StudentResponse(
            student.Id,
            student.StudentNumber,
            student.FirstName,
            student.LastName,
            student.FullName,
            student.GetProfile(),
            student.CreatedAtUtc,
            student.UpdatedAtUtc);
    }
}
