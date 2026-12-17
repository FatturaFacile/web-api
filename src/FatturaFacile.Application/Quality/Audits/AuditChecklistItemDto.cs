// <copyright file="AuditChecklistItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Audits;

/// <summary>One requirement of a checklist.</summary>
public sealed record AuditChecklistItemDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the audit.</summary>
    public Guid AuditId { get; init; }

    /// <summary>Gets the position.</summary>
    public int Position { get; init; }

    /// <summary>Gets the clause.</summary>
    public string? Clause { get; init; }

    /// <summary>Gets the requirement.</summary>
    public string Requirement { get; init; } = string.Empty;

    /// <summary>Gets the result.</summary>
    public string Result { get; init; } = string.Empty;

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
