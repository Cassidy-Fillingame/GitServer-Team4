using AssignmentSubmissions.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AssignmentSubmissions.Infrastructure.Persistence.Configurations;

/// <summary>
/// Configures assignment persistence.
/// </summary>
public sealed class AssignmentConfiguration : IEntityTypeConfiguration<Assignment>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Assignment> builder)
    {
        builder.HasKey(assignment => assignment.AssignmentId);
        builder.Property(assignment => assignment.Title).HasMaxLength(200).IsRequired();
        builder.HasMany(assignment => assignment.Submissions)
            .WithOne(submission => submission.Assignment)
            .HasForeignKey(submission => submission.AssignmentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
