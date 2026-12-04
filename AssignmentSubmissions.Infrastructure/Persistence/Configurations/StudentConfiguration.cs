using AssignmentSubmissions.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AssignmentSubmissions.Infrastructure.Persistence.Configurations;

/// <summary>
/// Configures student persistence.
/// </summary>
public sealed class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.HasKey(student => student.StudentId);
        builder.Property(student => student.Name).HasMaxLength(200).IsRequired();
        builder.HasMany(student => student.Submissions)
            .WithOne(submission => submission.Student)
            .HasForeignKey(submission => submission.StudentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
