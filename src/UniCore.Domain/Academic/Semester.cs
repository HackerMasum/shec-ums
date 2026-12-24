namespace UniCore.Domain.Academic;

public sealed class Semester : IAcademicRecord
{
    private Semester() { }
    public Semester(AcademicData data) { Id = Guid.NewGuid(); Update(data); }
    public Guid Id { get; private set; }
    public string Code { get; private set; } = "";
    public string Name { get; private set; } = "";
    public string? Description { get; private set; }
    public bool IsActive { get; private set; }
    public Guid ParentId { get; private set; }
    public int SemesterNumber { get; private set; }

    public void Update(AcademicData data)
    {
        data = AcademicRules.Normalize(data);
        var parentId = AcademicRules.RequireParent(data.ParentId);
        var detail = AcademicRules.SemesterNumber(data.SemesterNumber);
        Code = data.Code;
        Name = data.Name;
        Description = data.Description;
        IsActive = data.IsActive;
        ParentId = parentId;
        SemesterNumber = detail;
    }

    public AcademicData ToData() => new(Code, Name, Description, ParentId: ParentId, SemesterNumber: SemesterNumber, IsActive: IsActive);
}
