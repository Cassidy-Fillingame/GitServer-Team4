using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using GitServerDomain.Entities;

namespace GitServerApi.Contracts;

/// <summary>Payload for creating a new assignment.</summary>
public sealed record CreateAssignmentRequest
{
    /// <summary>Gets the assignment name.</summary>
    [Required]
    [MaxLength(Assignment.NameMaxLength)]
    public required string Name { get; init; }

    /// <summary>Gets the assignment description.</summary>
    [Required]
    [MaxLength(Assignment.DescriptionMaxLength)]
    public required string Description { get; init; }

    /// <summary>Gets the due date and time, including its UTC offset.</summary>
    [Required]
    [JsonConverter(typeof(ExplicitOffsetDateTimeJsonConverter))]
    public required DateTimeOffset? DueDate { get; init; }
}
