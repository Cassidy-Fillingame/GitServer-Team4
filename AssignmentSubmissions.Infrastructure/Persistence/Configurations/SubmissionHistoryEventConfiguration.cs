using AssignmentSubmissions.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AssignmentSubmissions.Infrastructure.Persistence.Configurations;

/// <summary>
/// Configures submission history event persistence.
/// </summary>
public sealed class SubmissionHistoryEventConfiguration : IEntityTypeConfiguration<SubmissionHistoryEvent>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<SubmissionHistoryEvent> builder)
    {
        builder.HasKey(historyEvent => historyEvent.SubmissionHistoryEventId);
        builder.Property(historyEvent => historyEvent.EventType)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();
        builder.Property(historyEvent => historyEvent.TimestampUtc).IsRequired();
        builder.Property(historyEvent => historyEvent.Description)
            .HasMaxLength(SubmissionHistoryEvent.MaximumDescriptionLength)
            .IsRequired();
        builder.HasIndex(historyEvent => new { historyEvent.SubmissionId, historyEvent.TimestampUtc });
    }
}
