// <copyright file="AuditDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Audits;

/// <summary>An audit; the checklist and the findings are filled outside the list.</summary>
public sealed record AuditDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number.</summary>
    public string Number { get; init; } = string.Empty;

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the scope.</summary>
    public string? Scope { get; init; }

    /// <summary>Gets the type.</summary>
    public string AuditType { get; init; } = string.Empty;

    /// <summary>Gets the planned date.</summary>
    public DateOnly PlannedDate { get; init; }

    /// <summary>Gets the date the audit was started.</summary>
    public DateOnly? PerformedDate { get; init; }

    /// <summary>Gets the lead auditor.</summary>
    public Guid? LeadAuditorId { get; init; }

    /// <summary>Gets the audited area or party.</summary>
    public string? Auditee { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the closing summary.</summary>
    public string? Summary { get; init; }

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the time of the last change.</summary>
    public DateTime? UpdatedAt { get; init; }

    /// <summary>Gets the checklist.</summary>
    public IReadOnlyList<AuditChecklistItemDto>? Checklist { get; init; }

    /// <summary>Gets the findings.</summary>
    public IReadOnlyList<AuditFindingDto>? Findings { get; init; }
}
