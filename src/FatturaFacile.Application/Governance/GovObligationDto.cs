// <copyright file="GovObligationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Governance;

/// <summary>An entry of the compliance calendar.</summary>
public sealed record GovObligationDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the template it was seeded from.</summary>
    public string? TemplateKey { get; init; }

    /// <summary>Gets the framework.</summary>
    public string Framework { get; init; } = string.Empty;

    /// <summary>Gets the jurisdiction.</summary>
    public string Jurisdiction { get; init; } = string.Empty;

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the legal reference.</summary>
    public string? LegalReference { get; init; }

    /// <summary>Gets how often it recurs.</summary>
    public string Recurrence { get; init; } = string.Empty;

    /// <summary>Gets the next due date.</summary>
    public DateOnly DueDate { get; init; }

    /// <summary>Gets the days of notice.</summary>
    public int ReminderDays { get; init; }

    /// <summary>Gets the owner.</summary>
    public Guid? OwnerId { get; init; }

    /// <summary>Gets the owner by name.</summary>
    public GovPersonDto? Owner { get; init; }

    /// <summary>Gets the state.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether an open obligation is past its due date.</summary>
    public bool IsOverdue { get; init; }

    /// <summary>Gets a value indicating whether an open obligation is within its days of notice.</summary>
    public bool IsDueSoon { get; init; }

    /// <summary>Gets the day of the last fulfilment.</summary>
    public DateOnly? LastCompletedAt { get; init; }

    /// <summary>Gets who fulfilled it last.</summary>
    public GovPersonDto? LastCompletedBy { get; init; }

    /// <summary>Gets the evidence document.</summary>
    public Guid? EvidenceDocumentId { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets when it was added.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets when it last changed.</summary>
    public DateTime? UpdatedAt { get; init; }
}
