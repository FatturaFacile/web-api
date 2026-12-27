// <copyright file="MaintenanceWindowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>A maintenance window.</summary>
public sealed record MaintenanceWindowDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the message.</summary>
    public string? Message { get; init; }

    /// <summary>Gets the affected components; none means the whole platform.</summary>
    public IReadOnlyList<string> Components { get; init; } = [];

    /// <summary>Gets the start (UTC).</summary>
    public DateTime StartsAt { get; init; }

    /// <summary>Gets the end (UTC).</summary>
    public DateTime EndsAt { get; init; }
}
