using System;
using UniCore.Domain.Students;
using UniCore.Validation;
using Xunit;

namespace UniCore.Domain.Tests;

public sealed class StudentValidationTests
{
    [Theory]
    [InlineData("StudentNumber", "84/22")]
    [InlineData("StudentNumber", "CSE 001")]
    [InlineData("StudentNumber", " CSE   001 ")]
    [InlineData("StudentNumber", "UC-DEMO-0001")]
    [InlineData("FirstName", "Abdullah")]
    [InlineData("LastName", "Al-Amin")]
    [InlineData("FatherName", "Md. Rahman")]
    [InlineData("Phone", "01712345678")]
    [InlineData("Phone", "+8801712345678")]
    [InlineData("PersonalEmail", "student@example.com")]
    [InlineData("AcademicSession", "2025-2026")]
    [InlineData("Semester", "7th")]
    [InlineData("Semester", "7")]
    [InlineData("BloodGroup", "AB+")]
    [InlineData("Status", "Active")]
    [InlineData("AlternativePhone", null)]
    public void ValidFields_AreAccepted(
        string key, string? value)
    {
        Assert.Null(StudentValidation.Validate(key, value));
    }

    [Theory]
    [InlineData("StudentNumber", "")]
    [InlineData("StudentNumber", "@#$123")]
    [InlineData("FirstName", "Masum123")]
    [InlineData("LastName", "")]
    [InlineData("BanglaName", "ABCDEFG")]
    [InlineData("MotherName", "12345ABC")]
    [InlineData("FatherName", "12345")]
    [InlineData("GuardianName", "@#$")]
    [InlineData("Phone", "01712345")]
    [InlineData("AlternativePhone", "123456789012345678")]
    [InlineData("PersonalEmail", "student@gmail")]
    [InlineData("InstitutionalEmail", "invalid")]
    [InlineData("AcademicSession", "2022-2025")]
    [InlineData("AcademicSession", "random")]
    [InlineData("Semester", "1th")]
    [InlineData("Semester", "99")]
    [InlineData("BloodGroup", "XYZ")]
    [InlineData("Gender", "Invalid")]
    [InlineData("Status", "Unknown")]
    [InlineData("StudyShift", "Invalid")]
    [InlineData("AdmissionType", "Invalid")]
    public void InvalidFields_AreRejected(
        string key, string? value)
    {
        Assert.NotNull(StudentValidation.Validate(key, value));
    }

    [Fact]
    public void StudentNumber_NormalizesWhitespace()
    {
        Assert.Equal("CSE 001",
            StudentValidation.NormalizeStudentNumber(
                " CSE   001 "));
    }

    [Fact]
    public void BengaliName_IsAccepted()
    {
        Assert.Null(StudentValidation.Validate(
            "BanglaName",
            "\u09B0\u09BE\u09B9\u09BF\u09AE"));
    }

    [Fact]
    public void FutureBirthDate_IsRejected()
    {
        Assert.NotNull(StudentValidation.Validate(
            "DateOfBirth",
            DateTime.Today.AddDays(1).ToString("yyyy-MM-dd")));
    }

    [Fact]
    public void TodayBirthDate_IsRejected()
    {
        Assert.NotNull(StudentValidation.Validate(
            "DateOfBirth",
            DateTime.Today.ToString("yyyy-MM-dd")));
    }

    [Fact]
    public void SameBirthAndAdmissionDate_IsRejected()
    {
        var date = new DateOnly(2002, 8, 20);

        Assert.NotNull(
            StudentValidation.ValidateDates(date, date));
    }

    [Fact]
    public void AdmissionBeforeBirth_IsRejected()
    {
        Assert.NotNull(StudentValidation.ValidateDates(
            new DateOnly(2002, 8, 20),
            new DateOnly(2001, 1, 1)));
    }

    [Fact]
    public void ValidAdmissionDate_IsAccepted()
    {
        Assert.Null(StudentValidation.ValidateDates(
            new DateOnly(2002, 8, 20),
            new DateOnly(2022, 1, 1)));
    }

    [Fact]
    public void Domain_RejectsInvalidStudentNumber()
    {
        Assert.Throws<ArgumentException>(() =>
            Student.Create("@#$", "First", "Last"));
    }

    [Fact]
    public void Domain_RejectsInvalidStudentName()
    {
        Assert.Throws<ArgumentException>(() =>
            Student.Create("TEST-001", "First123", "Last"));
    }

    [Fact]
    public void Domain_RejectsInvalidProfileEmail()
    {
        var student = Student.Create(
            "TEST-001", "First", "Last");

        Assert.Throws<ArgumentException>(() =>
            student.UpdateProfile(new StudentProfile
            {
                PersonalEmail = "student@gmail"
            }));
    }

    [Fact]
    public void Domain_RejectsInvalidProfilePhone()
    {
        var student = Student.Create(
            "TEST-001", "First", "Last");

        Assert.Throws<ArgumentException>(() =>
            student.UpdateProfile(new StudentProfile
            {
                Phone = "123456789012345678"
            }));
    }

    [Fact]
    public void Domain_RejectsInvalidDateCombination()
    {
        var student = Student.Create(
            "TEST-001", "First", "Last");

        Assert.Throws<ArgumentException>(() =>
            student.UpdateProfile(new StudentProfile
            {
                DateOfBirth = new DateOnly(2002, 8, 20),
                AdmissionDate = new DateOnly(2002, 8, 20)
            }));
    }

    [Fact]
    public void InvalidProfile_DoesNotOverwriteExistingData()
    {
        var student = Student.Create(
            "TEST-001", "First", "Last");

        student.UpdateProfile(new StudentProfile
        {
            PersonalEmail = "original@example.com",
            Phone = "01712345678"
        });

        Assert.Throws<ArgumentException>(() =>
            student.UpdateProfile(new StudentProfile
            {
                PersonalEmail = "changed@example.com",
                Phone = "invalid"
            }));

        Assert.Equal(
            "original@example.com",
            student.PersonalEmail);

        Assert.Equal(
            "01712345678",
            student.Phone);
    }
}