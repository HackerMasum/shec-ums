using Npgsql;
using Microsoft.EntityFrameworkCore;
using ShEC.UMS.Application.Students;
using ShEC.UMS.Domain.Students;
using ShEC.UMS.Infrastructure.Persistence;

namespace ShEC.UMS.Infrastructure.Persistence.Repositories;

public sealed class StudentRepository(
    ShECUmsDbContext dbContext) : IStudentRepository
{
    public async Task<IReadOnlyList<Student>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await dbContext.Students
            .AsNoTracking()
            .OrderBy(student => student.StudentNumber)
            .ToListAsync(cancellationToken);
    }

    public Task<Student?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return dbContext.Students
            .FirstOrDefaultAsync(
                student => student.Id == id,
                cancellationToken);
    }

    public Task<bool> StudentNumberExistsAsync(
        string studentNumber,
        CancellationToken cancellationToken = default)
    {
        return dbContext.Students
            .AnyAsync(
                student => student.StudentNumber == studentNumber,
                cancellationToken);
    }

    public async Task AddAsync(
        Student student,
        CancellationToken cancellationToken = default)
    {
        await dbContext.Students.AddAsync(student, cancellationToken);

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is PostgresException postgresException
                && postgresException.SqlState == PostgresErrorCodes.UniqueViolation
                && postgresException.ConstraintName == "IX_students_student_number")
        {
            dbContext.Entry(student).State = EntityState.Detached;

            throw new StudentNumberAlreadyExistsException(
                student.StudentNumber);
        }
    }

    public async Task UpdateAsync(
        Student student,
        CancellationToken cancellationToken = default)
    {
        dbContext.Students.Update(student);

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is PostgresException postgresException
                && postgresException.SqlState == PostgresErrorCodes.UniqueViolation
                && postgresException.ConstraintName == "IX_students_student_number")
        {
            dbContext.Entry(student).State = EntityState.Detached;

            throw new StudentNumberAlreadyExistsException(
                student.StudentNumber);
        }
    }

    public async Task DeleteAsync(
        Student student,
        CancellationToken cancellationToken = default)
    {
        dbContext.Students.Remove(student);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
