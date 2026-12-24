using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UniCore.Domain.Students;

namespace UniCore.Infrastructure.Persistence.Configurations;

public sealed class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.ToTable("students");

        builder.HasKey(student => student.Id);

        builder.Property(student => student.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(student => student.StudentNumber)
            .HasColumnName("student_number")
            .HasMaxLength(50)
            .IsRequired();

        builder.HasIndex(student => student.StudentNumber)
            .IsUnique();

        builder.Property(student => student.FirstName)
            .HasColumnName("first_name")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(student => student.LastName)
            .HasColumnName("last_name")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(student => student.BanglaName)
            .HasColumnName("bangla_name")
            .HasMaxLength(200);

        builder.Property(student => student.Gender)
            .HasColumnName("gender")
            .HasMaxLength(30);

        builder.Property(student => student.BloodGroup)
            .HasColumnName("blood_group")
            .HasMaxLength(10);

        builder.Property(student => student.Nationality)
            .HasColumnName("nationality")
            .HasMaxLength(80);

        builder.Property(student => student.AdmissionNumber)
            .HasColumnName("admission_number")
            .HasMaxLength(50);

        builder.Property(student => student.RegistrationNumber)
            .HasColumnName("registration_number")
            .HasMaxLength(50);

        builder.Property(student => student.RollNumber)
            .HasColumnName("roll_number")
            .HasMaxLength(50);

        builder.Property(student => student.Phone)
            .HasColumnName("phone")
            .HasMaxLength(30);

        builder.Property(student => student.AlternativePhone)
            .HasColumnName("alternative_phone")
            .HasMaxLength(30);

        builder.Property(student => student.PersonalEmail)
            .HasColumnName("personal_email")
            .HasMaxLength(254);

        builder.Property(student => student.InstitutionalEmail)
            .HasColumnName("institutional_email")
            .HasMaxLength(254);

        builder.Property(student => student.PresentAddress)
            .HasColumnName("present_address")
            .HasMaxLength(500);

        builder.Property(student => student.PermanentAddress)
            .HasColumnName("permanent_address")
            .HasMaxLength(500);

        builder.Property(student => student.FatherName)
            .HasColumnName("father_name")
            .HasMaxLength(200);

        builder.Property(student => student.FatherOccupation)
            .HasColumnName("father_occupation")
            .HasMaxLength(100);

        builder.Property(student => student.FatherPhone)
            .HasColumnName("father_phone")
            .HasMaxLength(30);

        builder.Property(student => student.MotherName)
            .HasColumnName("mother_name")
            .HasMaxLength(200);

        builder.Property(student => student.MotherOccupation)
            .HasColumnName("mother_occupation")
            .HasMaxLength(100);

        builder.Property(student => student.MotherPhone)
            .HasColumnName("mother_phone")
            .HasMaxLength(30);

        builder.Property(student => student.GuardianName)
            .HasColumnName("guardian_name")
            .HasMaxLength(200);

        builder.Property(student => student.GuardianRelationship)
            .HasColumnName("guardian_relationship")
            .HasMaxLength(50);

        builder.Property(student => student.GuardianPhone)
            .HasColumnName("guardian_phone")
            .HasMaxLength(30);

        builder.Property(student => student.GuardianAddress)
            .HasColumnName("guardian_address")
            .HasMaxLength(500);

        builder.Property(student => student.Faculty)
            .HasColumnName("faculty")
            .HasMaxLength(150);

        builder.Property(student => student.Department)
            .HasColumnName("department")
            .HasMaxLength(150);

        builder.Property(student => student.Program)
            .HasColumnName("program")
            .HasMaxLength(150);

        builder.Property(student => student.AcademicSession)
            .HasColumnName("academic_session")
            .HasMaxLength(30);

        builder.Property(student => student.Batch)
            .HasColumnName("batch")
            .HasMaxLength(50);

        builder.Property(student => student.Semester)
            .HasColumnName("semester")
            .HasMaxLength(30);

        builder.Property(student => student.Section)
            .HasColumnName("section")
            .HasMaxLength(30);

        builder.Property(student => student.AdmissionType)
            .HasColumnName("admission_type")
            .HasMaxLength(50);

        builder.Property(student => student.StudyShift)
            .HasColumnName("study_shift")
            .HasMaxLength(30);

        builder.Property(student => student.Remarks)
            .HasColumnName("remarks")
            .HasMaxLength(1000);


        builder.Property(student => student.DateOfBirth)
            .HasColumnName("date_of_birth")
            .HasColumnType("date");

        builder.Property(student => student.AdmissionDate)
            .HasColumnName("admission_date")
            .HasColumnType("date");

        builder.Property(student => student.Status)
            .HasColumnName("status")
            .HasMaxLength(30)
            .HasDefaultValue("Active")
            .IsRequired();

        builder.Property(student => student.CreatedAtUtc)
            .HasColumnName("created_at_utc");

        builder.Property(student => student.UpdatedAtUtc)
            .HasColumnName("updated_at_utc");

        builder.HasIndex(student => student.Status);
        builder.Ignore(student => student.FullName);
    }
}
