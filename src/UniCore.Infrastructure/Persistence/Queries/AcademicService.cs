using Microsoft.EntityFrameworkCore;
using Npgsql;
using UniCore.Application.Academic;
using UniCore.Domain.Academic;

namespace UniCore.Infrastructure.Persistence.Queries;

public sealed class AcademicService(UniCoreDbContext db) : IAcademicService
{
    public Task<IReadOnlyList<AcademicResponse>> GetAllAsync(string kind, CancellationToken ct)
        => kind switch
        {
            "faculties" => ListAsync<Faculty>(ct),
            "departments" => ListAsync<Department>(ct),
            "programs" => ListAsync<Program>(ct),
            "semesters" => ListAsync<Semester>(ct),
            "courses" => ListAsync<Course>(ct),

            _ => throw new ArgumentException("Unknown academic record type.")
        };

    public Task<AcademicResponse> CreateAsync(string kind, AcademicData data, CancellationToken ct)
        => SaveAsync(kind, null, data, ct);

    public Task<AcademicResponse> UpdateAsync(string kind, Guid id, AcademicData data, CancellationToken ct)
        => SaveAsync(kind, id, data, ct);

    private async Task<IReadOnlyList<AcademicResponse>> ListAsync<T>(CancellationToken ct)
        where T : class, IAcademicRecord
    {
        var rows = await db.Set<T>().AsNoTracking()
            .OrderBy(x => EF.Property<string>(x, "Code")).ToListAsync(ct);
        return rows.Select(x => new AcademicResponse(x.Id, x.ToData())).ToArray();
    }

    private async Task<AcademicResponse> SaveAsync(
        string kind, Guid? id, AcademicData data, CancellationToken ct)
    {
        data = AcademicRules.Normalize(data);
        return kind switch
        {
            "faculties" => await SaveRecordAsync(id, data with { ParentId = null }, x => new Faculty(x), null, ct),
            "departments" => await SaveRecordAsync(id, data, x => new Department(x), typeof(Faculty), ct),
            "programs" => await SaveRecordAsync(id, data, x => new Program(x), typeof(Department), ct),
            "semesters" => await SaveRecordAsync(id, data, x => new Semester(x), typeof(Program), ct),
            "courses" => await SaveRecordAsync(id, data, x => new Course(x), typeof(Semester), ct),

            _ => throw new ArgumentException("Unknown academic record type.")
        };
    }

    private async Task<AcademicResponse> SaveRecordAsync<T>(
        Guid? id, AcademicData data, Func<AcademicData, T> factory,
        Type? parentType, CancellationToken ct) where T : class, IAcademicRecord
    {
        var set = db.Set<T>();
        T? existing = null;
        if (id.HasValue)
        {
            existing = await set.FindAsync(new object?[] { id.Value }, ct)
                ?? throw new KeyNotFoundException("Academic record not found.");
        }
        if (parentType is not null)
        {
            var parentId = AcademicRules.RequireParent(data.ParentId);
            var parent = await db.FindAsync(parentType, new object?[] { parentId }, ct) as IAcademicRecord;
            if (parent is null)
                throw new ArgumentException("Selected parent does not exist.");
            if (data.IsActive && !parent.IsActive)
                throw new AcademicConflictException("Reactivate the parent before activating this record.");
            if (existing is not null && existing.ToData().ParentId != parentId)
                throw new AcademicConflictException("Moving existing records to another parent is not supported in this version.");
        }

        if (existing is not null && existing.IsActive && !data.IsActive)
        {
            var hasActiveChildren = existing switch
            {
                Faculty => await HasActiveChildren<Department>(existing.Id, ct),
                Department => await HasActiveChildren<Program>(existing.Id, ct) ||
                    await db.Set<UniCore.Domain.Teachers.Teacher>().AnyAsync(x => x.DepartmentId == existing.Id && x.Status == "Active", ct),
                Program => await HasActiveChildren<Semester>(existing.Id, ct),
                Semester => await HasActiveChildren<Course>(existing.Id, ct),
                _ => false
            };
            if (hasActiveChildren)
                throw new AcademicConflictException("Archive active child records first.");
        }

        // Construct first so all domain rules are checked before updating tracked state.
        var validated = factory(data);
        var item = existing ?? validated;
        if (existing is null)
            set.Add(item);
        else
            item.Update(validated.ToData());

        try { await db.SaveChangesAsync(ct); }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException pg &&
            pg.SqlState is PostgresErrorCodes.UniqueViolation or PostgresErrorCodes.ForeignKeyViolation)
        {
            throw new AcademicConflictException("Code or semester number already exists, or a related record has changed.");
        }
        return new AcademicResponse(item.Id, item.ToData());
    }

    private Task<bool> HasActiveChildren<T>(Guid parentId, CancellationToken ct)
        where T : class, IAcademicRecord
        => db.Set<T>().AnyAsync(x => EF.Property<Guid>(x, "ParentId") == parentId &&
            EF.Property<bool>(x, "IsActive"), ct);
}
