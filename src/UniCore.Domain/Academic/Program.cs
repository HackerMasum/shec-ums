namespace UniCore.Domain.Academic;

public sealed class Program : IAcademicRecord
{
    private Program() { }
    public Program(AcademicData data) { Id = Guid.NewGuid(); Update(data); }
    public Guid Id { get; private set; }
    public string Code { get; private set; } = "";
    public string Name { get; private set; } = "";
    public string? Description { get; private set; }
    public bool IsActive { get; private set; }
    public Guid ParentId { get; private set; }
    public int DurationYears { get; private set; }

    public void Update(AcademicData data)
    {
        data = AcademicRules.Normalize(data);
        var parentId = AcademicRules.RequireParent(data.ParentId);
        var detail = AcademicRules.Duration(data.DurationYears);
        Code = data.Code;
        Name = data.Name;
        Description = data.Description;
        IsActive = data.IsActive;
        ParentId = parentId;
        DurationYears = detail;
    }

    public AcademicData ToData() => new(Code, Name, Description, ParentId: ParentId, DurationYears: DurationYears, IsActive: IsActive);
}
