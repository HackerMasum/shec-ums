using Microsoft.EntityFrameworkCore;
using UniCore.Domain.Academic;

namespace UniCore.Infrastructure.Persistence.Configurations;

public static class AcademicConfiguration
{
    public static void Configure(ModelBuilder model)
    {
        model.Entity<Faculty>(entity =>
        {
            entity.ToTable("academic_faculties");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
            entity.Property(x => x.Code).HasColumnName("code").HasMaxLength(30).IsRequired();
            entity.Property(x => x.Name).HasColumnName("name").HasMaxLength(150).IsRequired();
            entity.Property(x => x.Description).HasColumnName("description").HasMaxLength(500);
            entity.Property(x => x.IsActive).HasColumnName("is_active");
            entity.HasIndex(x => x.Code).IsUnique();
        });
        model.Entity<Department>(entity =>
        {
            entity.ToTable("academic_departments");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
            entity.Property(x => x.Code).HasColumnName("code").HasMaxLength(30).IsRequired();
            entity.Property(x => x.Name).HasColumnName("name").HasMaxLength(150).IsRequired();
            entity.Property(x => x.Description).HasColumnName("description").HasMaxLength(500);
            entity.Property(x => x.IsActive).HasColumnName("is_active");
            entity.Property(x => x.ParentId).HasColumnName("parent_id");
            entity.HasOne<Faculty>().WithMany().HasForeignKey(x => x.ParentId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => x.Code).IsUnique();
        });
        model.Entity<Program>(entity =>
        {
            entity.ToTable("academic_programs");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
            entity.Property(x => x.Code).HasColumnName("code").HasMaxLength(30).IsRequired();
            entity.Property(x => x.Name).HasColumnName("name").HasMaxLength(150).IsRequired();
            entity.Property(x => x.Description).HasColumnName("description").HasMaxLength(500);
            entity.Property(x => x.IsActive).HasColumnName("is_active");
            entity.Property(x => x.ParentId).HasColumnName("parent_id");
            entity.HasOne<Department>().WithMany().HasForeignKey(x => x.ParentId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => x.Code).IsUnique();
            entity.Property(x => x.DurationYears).HasColumnName("duration_years");
        });
        model.Entity<Semester>(entity =>
        {
            entity.ToTable("academic_semesters");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
            entity.Property(x => x.Code).HasColumnName("code").HasMaxLength(30).IsRequired();
            entity.Property(x => x.Name).HasColumnName("name").HasMaxLength(150).IsRequired();
            entity.Property(x => x.Description).HasColumnName("description").HasMaxLength(500);
            entity.Property(x => x.IsActive).HasColumnName("is_active");
            entity.Property(x => x.ParentId).HasColumnName("parent_id");
            entity.HasOne<Program>().WithMany().HasForeignKey(x => x.ParentId).OnDelete(DeleteBehavior.Restrict);
            entity.Property(x => x.SemesterNumber).HasColumnName("semester_number");
            entity.HasIndex(x => new { x.ParentId, x.Code }).IsUnique();
            entity.HasIndex(x => new { x.ParentId, x.SemesterNumber }).IsUnique();
        });
        model.Entity<Course>(entity =>
        {
            entity.ToTable("academic_courses");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
            entity.Property(x => x.Code).HasColumnName("code").HasMaxLength(30).IsRequired();
            entity.Property(x => x.Name).HasColumnName("name").HasMaxLength(150).IsRequired();
            entity.Property(x => x.Description).HasColumnName("description").HasMaxLength(500);
            entity.Property(x => x.IsActive).HasColumnName("is_active");
            entity.Property(x => x.ParentId).HasColumnName("parent_id");
            entity.HasOne<Semester>().WithMany().HasForeignKey(x => x.ParentId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => x.Code).IsUnique();
            entity.Property(x => x.Credits).HasColumnName("credits").HasPrecision(4, 2);
            entity.Property(x => x.CourseType).HasColumnName("course_type").HasMaxLength(12).IsRequired();
        });
    }
}
