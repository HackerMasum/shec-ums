namespace UniCore.Domain.Academic;

public sealed class Faculty : IAcademicRecord
{
    private Faculty() { }
    public Faculty(AcademicData data) { Id = Guid.NewGuid(); Update(data); }
    public Guid Id { get; private set; }
    public string Code { get; private set; } = "";
    public string Name { get; private set; } = "";
    public string? Description { get; private set; }
    public bool IsActive { get; private set; }

    public void Update(AcademicData data)
    {
        data = AcademicRules.Normalize(data);
        Code = data.Code;
        Name = data.Name;
        Description = data.Description;
        IsActive = data.IsActive;
    }

    public AcademicData ToData() => new(Code, Name, Description, IsActive: IsActive);
}
