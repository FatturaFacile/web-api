// <copyright file="TracedRequestDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>A sampled request found by the explorer.</summary>
public sealed record TracedRequestDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the company.</summary>
    public Guid? TenantId { get; init; }

    /// <summary>Gets the method.</summary>
    public string Method { get; init; } = string.Empty;

    /// <summary>Gets the route template.</summary>
    public string Route { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public int StatusCode { get; init; }

    /// <summary>Gets the duration.</summary>
    public double DurationMs { get; init; }

    /// <summary>Gets the database commands.</summary>
    public int DbQueryCount { get; init; }

    /// <summary>Gets the database time.</summary>
    public double DbTimeMs { get; init; }

    /// <summary>Gets the trace.</summary>
    public string? TraceId { get; init; }

    /// <summary>Gets the correlation.</summary>
    public string? CorrelationId { get; init; }

    /// <summary>Gets the capture instant (UTC).</summary>
    public DateTime CapturedAt { get; init; }
}
