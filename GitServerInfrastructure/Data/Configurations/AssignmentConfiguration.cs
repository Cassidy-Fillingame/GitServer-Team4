using GitServerDomain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GitServerInfrastructure.Data.Configurations;

/// <summary>Configures the assignment database mapping.</summary>
public sealed class AssignmentConfiguration : IEntityTypeConfiguration<Assignment>
{
    internal const string NormalizedNameIndexName = "UX_Assignments_NormalizedName";

    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Assignment> builder)
    {
        builder.HasKey(assignment => assignment.AssignmentId);

        builder.Property(assignment => assignment.Name)
            .IsRequired()
            .HasMaxLength(Assignment.NameMaxLength);

        builder.Property(assignment => assignment.NormalizedName)
            .IsRequired()
            .HasMaxLength(Assignment.NameMaxLength);

        builder.HasIndex(assignment => assignment.NormalizedName)
            .IsUnique()
            .HasDatabaseName(NormalizedNameIndexName);

        builder.Property(assignment => assignment.Description)
            .IsRequired()
            .HasMaxLength(Assignment.DescriptionMaxLength);

        builder.Property(assignment => assignment.DueDate)
            .IsRequired()
            .HasColumnType("timestamp with time zone");
    }
}
