using Microsoft.EntityFrameworkCore;
using Npgsql;
using UniCore.Application.Teachers;
using UniCore.Domain.Academic;
using UniCore.Domain.Teachers;

namespace UniCore.Infrastructure.Persistence.Queries;

public sealed class TeacherService(UniCoreDbContext db) : ITeacherService
{
    public async Task<IReadOnlyList<TeacherResponse>> GetAllAsync(CancellationToken ct)
    {
        var teachers = await db.Set<Teacher>().AsNoTracking().OrderBy(x => x.EmployeeNumber).ToListAsync(ct);
        var departments = await db.Set<Department>().AsNoTracking().ToDictionaryAsync(x => x.Id, ct);
        var counts = await db.Set<TeacherCourseAssignment>().GroupBy(x => x.TeacherId)
            .Select(g => new { TeacherId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.TeacherId, x => x.Count, ct);

        return teachers.Select(x => Response(x, departments[x.DepartmentId], counts.GetValueOrDefault(x.Id))).ToArray();
    }

    public async Task<TeacherResponse> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var teacher = await FindTeacherAsync(id, ct);
        return await ReadResponseAsync(teacher, ct);
    }

    public async Task<TeacherResponse> CreateAsync(TeacherData data, CancellationToken ct)
    {
        data = TeacherRules.Normalize(data);
        var department = await ValidateDepartmentAsync(data, ct);
        var teacher = new Teacher(data);
        db.Set<Teacher>().Add(teacher);
        await SaveAsync(ct);
        return Response(teacher, department, 0);
    }

    public async Task<TeacherResponse> UpdateAsync(Guid id, TeacherData data, CancellationToken ct)
    {
        data = TeacherRules.Normalize(data);
        var teacher = await FindTeacherAsync(id, ct);
        var department = await ValidateDepartmentAsync(data, ct);
        teacher.Update(data);
        await SaveAsync(ct);
        var count = await db.Set<TeacherCourseAssignment>().CountAsync(x => x.TeacherId == id, ct);
        return Response(teacher, department, count);
    }

    public async Task<IReadOnlyList<TeacherAssignmentResponse>> GetAssignmentsAsync(Guid id, CancellationToken ct)
    {
        await FindTeacherAsync(id, ct);
        var records = await (
            from assignment in db.Set<TeacherCourseAssignment>().AsNoTracking()
            join course in db.Set<Course>().AsNoTracking() on assignment.CourseId equals course.Id
            where assignment.TeacherId == id
            orderby course.Code
            select new TeacherAssignmentResponse(assignment.Id, assignment.TeacherId, assignment.CourseId,
                course.Code, course.Name, course.Credits, course.CourseType, course.IsActive, assignment.AssignedAtUtc)
        ).ToListAsync(ct);
        return records;
    }

    public async Task<TeacherAssignmentResponse> AssignAsync(Guid id, TeacherAssignmentRequest request, CancellationToken ct)
    {
        var teacher = await FindTeacherAsync(id, ct);
        if (teacher.Status != "Active")
            throw new TeacherConflictException("Only active teachers can receive new course assignments.");
        var course = await db.Set<Course>().FindAsync(new object?[] { request.CourseId }, ct)
            ?? throw new ArgumentException("Selected course was not found.");
        if (!course.IsActive)
            throw new TeacherConflictException("Archived courses cannot receive new assignments.");

        var assignment = new TeacherCourseAssignment(id, course.Id);
        db.Set<TeacherCourseAssignment>().Add(assignment);
        await SaveAsync(ct);
        return new(assignment.Id, id, course.Id, course.Code, course.Name, course.Credits,
            course.CourseType, course.IsActive, assignment.AssignedAtUtc);
    }

    public async Task RemoveAssignmentAsync(Guid id, Guid assignmentId, CancellationToken ct)
    {
        var assignment = await db.Set<TeacherCourseAssignment>()
            .SingleOrDefaultAsync(x => x.Id == assignmentId && x.TeacherId == id, ct)
            ?? throw new KeyNotFoundException("Course assignment not found.");
        db.Set<TeacherCourseAssignment>().Remove(assignment);
        await SaveAsync(ct);
    }

    private async Task<Teacher> FindTeacherAsync(Guid id, CancellationToken ct)
        => await db.Set<Teacher>().FindAsync(new object?[] { id }, ct)
            ?? throw new KeyNotFoundException("Teacher not found.");

    private async Task<Department> ValidateDepartmentAsync(TeacherData data, CancellationToken ct)
    {
        var department = await db.Set<Department>().FindAsync(new object?[] { data.DepartmentId }, ct)
            ?? throw new ArgumentException("Selected department does not exist.");
        if (data.Status == "Active" && !department.IsActive)
            throw new TeacherConflictException("Select an active department for an active teacher.");
        return department;
    }

    private async Task<TeacherResponse> ReadResponseAsync(Teacher teacher, CancellationToken ct)
    {
        var department = await db.Set<Department>().FindAsync(new object?[] { teacher.DepartmentId }, ct)
            ?? throw new KeyNotFoundException("Department not found.");
        var count = await db.Set<TeacherCourseAssignment>().CountAsync(x => x.TeacherId == teacher.Id, ct);
        return Response(teacher, department, count);
    }

    private static TeacherResponse Response(Teacher teacher, Department department, int count)
        => new(teacher.Id, teacher.ToData(), department.Code, department.Name, count, teacher.CreatedAtUtc, teacher.UpdatedAtUtc);

    private async Task SaveAsync(CancellationToken ct)
    {
        try { await db.SaveChangesAsync(ct); }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException pg &&
            pg.SqlState is PostgresErrorCodes.UniqueViolation or PostgresErrorCodes.ForeignKeyViolation)
        {
            throw new TeacherConflictException("Employee number, email or course assignment already exists, or a related record changed.");
        }
    }
}
