using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UniCore.Domain.Students;

namespace UniCore.Infrastructure.Persistence.Configurations;

public sealed class StudentPhotoConfiguration
    : IEntityTypeConfiguration<StudentPhoto>
{
    public void Configure(
        EntityTypeBuilder<StudentPhoto> builder)
    {
        builder.ToTable("student_photos");

        builder.HasKey(photo => photo.StudentId);

        builder.Property(photo => photo.StudentId)
            .HasColumnName("student_id")
            .ValueGeneratedNever();

        builder.Property(photo => photo.ImageData)
            .HasColumnName("image_data")
            .HasColumnType("bytea")
            .IsRequired();

        builder.Property(photo => photo.ContentType)
            .HasColumnName("content_type")
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(photo => photo.SizeBytes)
            .HasColumnName("size_bytes")
            .IsRequired();

        builder.Property(photo => photo.UpdatedAtUtc)
            .HasColumnName("updated_at_utc")
            .IsRequired();

        builder.HasOne<Student>()
            .WithOne()
            .HasForeignKey<StudentPhoto>(
                photo => photo.StudentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
