// <copyright file="AuditFindingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Audits;

/// <summary>A finding of an audit.</summary>
public sealed record AuditFindingDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the audit.</summary>
    public Guid AuditId { get; init; }

    /// <summary>Gets the checklist item.</summary>
    public Guid? ChecklistItemId { get; init; }

    /// <summary>Gets the number.</summary>
    public string Number { get; init; } = string.Empty;

    /// <summary>Gets the classification.</summary>
    public string Classification { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Gets the non-conformity raised by the finding.</summary>
    public Guid? NonconformityId { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }
}
