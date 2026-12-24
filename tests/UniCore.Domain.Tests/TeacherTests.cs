using System;
using UniCore.Domain.Teachers;
using Xunit;

namespace UniCore.Domain.Tests;

public sealed class TeacherTests
{
    private static TeacherData Valid() => new("T-001", "Dr. Example Rahman", Guid.NewGuid(),
        "Lecturer", "Full-time", "Active", new DateOnly(2020, 1, 1),
        Email: "teacher@example.invalid", Phone: "01712345678");

    [Fact]
    public void NormalizesEmployeeNumberAndEmail()
    {
        var teacher = new Teacher(Valid() with { EmployeeNumber = " t-001 ", Email = "EXAMPLE@EXAMPLE.INVALID" });
        Assert.Equal("T-001", teacher.EmployeeNumber);
        Assert.Equal("example@example.invalid", teacher.Email);
    }

    [Theory]
    [InlineData("")]
    [InlineData("@#123")]
    public void RejectsEmployeeNumber(string code)
        => Assert.Throws<ArgumentException>(() => new Teacher(Valid() with { EmployeeNumber = code }));

    [Fact]
    public void RejectsInvalidName()
        => Assert.Throws<ArgumentException>(() => new Teacher(Valid() with { FullName = "Name123" }));

    [Fact]
    public void RejectsMissingDepartment()
        => Assert.Throws<ArgumentException>(() => new Teacher(Valid() with { DepartmentId = Guid.Empty }));

    [Theory]
    [InlineData("Invalid")]
    [InlineData("")]
    public void RejectsInvalidStatus(string status)
        => Assert.Throws<ArgumentException>(() => new Teacher(Valid() with { Status = status }));

    [Fact]
    public void RejectsFutureJoiningDate()
        => Assert.Throws<ArgumentException>(() => new Teacher(Valid() with { JoiningDate = DateOnly.FromDateTime(DateTime.Today.AddDays(1)) }));

    [Fact]
    public void RejectsInvalidPhone()
        => Assert.Throws<ArgumentException>(() => new Teacher(Valid() with { Phone = "invalid" }));

    [Fact]
    public void InvalidUpdatePreservesOriginal()
    {
        var teacher = new Teacher(Valid());
        Assert.Throws<ArgumentException>(() => teacher.Update(teacher.ToData() with { FullName = "New Name", Email = "bad" }));
        Assert.Equal("Dr. Example Rahman", teacher.FullName);
        Assert.Equal("teacher@example.invalid", teacher.Email);
    }

    [Fact]
    public void AssignmentRequiresBothIds()
        => Assert.Throws<ArgumentException>(() => new TeacherCourseAssignment(Guid.Empty, Guid.NewGuid()));
}
