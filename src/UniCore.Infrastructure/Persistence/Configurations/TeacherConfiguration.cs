using Microsoft.EntityFrameworkCore;
using UniCore.Domain.Academic;
using UniCore.Domain.Teachers;

namespace UniCore.Infrastructure.Persistence.Configurations;

public static class TeacherConfiguration
{
    public static void Configure(ModelBuilder model)
    {
        model.Entity<Teacher>(e =>
        {
            e.ToTable("teachers");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
            e.Property(x => x.EmployeeNumber).HasColumnName("employee_number").HasMaxLength(30).IsRequired();
            e.Property(x => x.FullName).HasColumnName("full_name").HasMaxLength(120).IsRequired();
            e.Property(x => x.DepartmentId).HasColumnName("department_id");
            e.Property(x => x.Designation).HasColumnName("designation").HasMaxLength(80).IsRequired();
            e.Property(x => x.EmploymentType).HasColumnName("employment_type").HasMaxLength(20).IsRequired();
            e.Property(x => x.Status).HasColumnName("status").HasMaxLength(20).IsRequired();
            e.Property(x => x.JoiningDate).HasColumnName("joining_date").HasColumnType("date");
            e.Property(x => x.Gender).HasColumnName("gender").HasMaxLength(20);
            e.Property(x => x.Email).HasColumnName("email").HasMaxLength(160);
            e.Property(x => x.Phone).HasColumnName("phone").HasMaxLength(20);
            e.Property(x => x.Qualification).HasColumnName("qualification").HasMaxLength(160);
            e.Property(x => x.Specialization).HasColumnName("specialization").HasMaxLength(160);
            e.Property(x => x.OfficeRoom).HasColumnName("office_room").HasMaxLength(50);
            e.Property(x => x.Address).HasColumnName("address").HasMaxLength(400);
            e.Property(x => x.Notes).HasColumnName("notes").HasMaxLength(500);
            e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc");
            e.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc");
            e.HasIndex(x => x.EmployeeNumber).IsUnique();
            e.HasIndex(x => x.Email).IsUnique();
            e.HasIndex(x => x.Status);
            e.HasOne<Department>().WithMany().HasForeignKey(x => x.DepartmentId).OnDelete(DeleteBehavior.Restrict);
        });
        model.Entity<TeacherCourseAssignment>(e =>
        {
            e.ToTable("teacher_course_assignments");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
            e.Property(x => x.TeacherId).HasColumnName("teacher_id");
            e.Property(x => x.CourseId).HasColumnName("course_id");
            e.Property(x => x.AssignedAtUtc).HasColumnName("assigned_at_utc");
            e.HasIndex(x => new { x.TeacherId, x.CourseId }).IsUnique();
            e.HasOne<Teacher>().WithMany().HasForeignKey(x => x.TeacherId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<Course>().WithMany().HasForeignKey(x => x.CourseId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
