// <copyright file="EightDActionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.QualityMaintenance.EightD;

/// <summary>An action of an 8D report.</summary>
public sealed record EightDActionDto
{
    /// <summary>Gets the id.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the report.</summary>
    public Guid EightDId { get; init; }

    /// <summary>Gets the discipline.</summary>
    public int Discipline { get; init; }

    /// <summary>Gets the type.</summary>
    public string Type { get; init; } = string.Empty;

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the assignee.</summary>
    public Guid? AssigneeId { get; init; }

    /// <summary>Gets the target date.</summary>
    public DateOnly? TargetDate { get; init; }

    /// <summary>Gets a value indicating whether it is pending past its target date.</summary>
    public bool IsOverdue { get; init; }

    /// <summary>Gets when it was done.</summary>
    public DateTime? CompletedAt { get; init; }

    /// <summary>Gets the evidence document.</summary>
    public Guid? EvidenceDocumentId { get; init; }

    /// <summary>Gets the evidence notes.</summary>
    public string? EvidenceNotes { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the mirrored CAPA action.</summary>
    public Guid? CapaActionId { get; init; }
}
