using System;
using UniCore.Domain.Academic;
using Xunit;

namespace UniCore.Domain.Tests;

public sealed class AcademicTests
{
    [Fact]
    public void FacultyNormalizesCodeAndName()
    {
        var faculty = new Faculty(new(" eng ", " Engineering "));
        Assert.Equal("ENG", faculty.Code);
        Assert.Equal("Engineering", faculty.Name);
        Assert.True(faculty.IsActive);
    }

    [Fact]
    public void MissingParentIsRejected()
        => Assert.Throws<ArgumentException>(() => new Department(new("CSE", "Computer Science")));

    [Theory]
    [InlineData(0)]
    [InlineData(9)]
    public void InvalidDurationIsRejected(int years)
        => Assert.Throws<ArgumentException>(() => new Program(
            new("BCSE", "Computer Science", ParentId: Guid.NewGuid(), DurationYears: years)));

    [Theory]
    [InlineData(0)]
    [InlineData(17)]
    public void InvalidSemesterIsRejected(int number)
        => Assert.Throws<ArgumentException>(() => new Semester(
            new("SEM", "Semester", ParentId: Guid.NewGuid(), SemesterNumber: number)));

    [Fact]
    public void InvalidCourseUpdateDoesNotChangeData()
    {
        var course = new Course(new("CSE101", "Programming", ParentId: Guid.NewGuid(),
            Credits: 3, CourseType: "Theory"));
        Assert.Throws<ArgumentException>(() => course.Update(course.ToData() with
            { Name = "Changed name", Credits = 0 }));
        Assert.Equal("Programming", course.Name);
        Assert.Equal(3m, course.Credits);
    }

    [Fact]
    public void ArchivePreservesIdentity()
    {
        var faculty = new Faculty(new("ENG", "Engineering"));
        var id = faculty.Id;
        faculty.Update(faculty.ToData() with { IsActive = false });
        Assert.Equal(id, faculty.Id);
        Assert.False(faculty.IsActive);
    }
}
