// <copyright file="PublicIncidentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>A published incident; it carries no metric, threshold or company.</summary>
public sealed record PublicIncidentDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the public title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the public message.</summary>
    public string? Message { get; init; }

    /// <summary>Gets the severity.</summary>
    public string Severity { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the component.</summary>
    public string? Component { get; init; }

    /// <summary>Gets the opening instant (UTC).</summary>
    public DateTime OpenedAt { get; init; }

    /// <summary>Gets the resolution instant (UTC).</summary>
    public DateTime? ResolvedAt { get; init; }
}
