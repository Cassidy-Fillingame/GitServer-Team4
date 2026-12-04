using AssignmentSubmissions.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AssignmentSubmissions.Infrastructure.Persistence.Configurations;

/// <summary>
/// Configures submission persistence.
/// </summary>
public sealed class SubmissionConfiguration : IEntityTypeConfiguration<Submission>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Submission> builder)
    {
        builder.ToTable(table =>
            table.HasCheckConstraint(
                "CK_Submissions_Content_MaxLength",
                "DATALENGTH([Content]) <= 40000"));
        builder.HasKey(submission => submission.SubmissionId);
        builder.Property(submission => submission.Content).HasMaxLength(20_000).IsRequired();
        builder.Property(submission => submission.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();
        builder.HasIndex(submission => submission.AssignmentId);
        builder.HasIndex(submission => submission.StudentId);
        builder.HasMany(submission => submission.HistoryEvents)
            .WithOne(historyEvent => historyEvent.Submission)
            .HasForeignKey(historyEvent => historyEvent.SubmissionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
