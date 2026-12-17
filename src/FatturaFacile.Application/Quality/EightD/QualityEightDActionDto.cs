// <copyright file="QualityEightDActionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.EightD;

/// <summary>A containment, corrective or preventive task of an 8D report.</summary>
public sealed record QualityEightDActionDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the kind: containment, corrective or preventive.</summary>
    public string Kind { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Gets the assignee.</summary>
    public Guid? AssigneeId { get; init; }

    /// <summary>Gets the due date.</summary>
    public DateOnly? DueDate { get; init; }

    /// <summary>Gets the status: open, in_progress, completed or cancelled.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the completion time.</summary>
    public DateTime? CompletedAt { get; init; }

    /// <summary>Gets a value indicating whether a pending task is past its due date.</summary>
    public bool IsOverdue { get; init; }

    /// <summary>Gets the evidence of completion.</summary>
    public string? EvidenceNotes { get; init; }
}
