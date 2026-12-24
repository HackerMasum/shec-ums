namespace UniCore.Domain.Academic;

public sealed class Course : IAcademicRecord
{
    private Course() { }
    public Course(AcademicData data) { Id = Guid.NewGuid(); Update(data); }
    public Guid Id { get; private set; }
    public string Code { get; private set; } = "";
    public string Name { get; private set; } = "";
    public string? Description { get; private set; }
    public bool IsActive { get; private set; }
    public Guid ParentId { get; private set; }
    public decimal Credits { get; private set; }
    public string CourseType { get; private set; } = "";

    public void Update(AcademicData data)
    {
        data = AcademicRules.Normalize(data);
        var parentId = AcademicRules.RequireParent(data.ParentId);
        var detail = AcademicRules.Credits(data.Credits);
        var courseType = AcademicRules.CourseType(data.CourseType);
        Code = data.Code;
        Name = data.Name;
        Description = data.Description;
        IsActive = data.IsActive;
        ParentId = parentId;
        Credits = detail;
        CourseType = courseType;
    }

    public AcademicData ToData() => new(Code, Name, Description, ParentId: ParentId, Credits: Credits, CourseType: CourseType, IsActive: IsActive);
}
