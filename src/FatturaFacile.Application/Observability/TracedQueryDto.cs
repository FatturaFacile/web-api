// <copyright file="TracedQueryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>A slow or repeated statement of the found traces.</summary>
public sealed record TracedQueryDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the company.</summary>
    public Guid? TenantId { get; init; }

    /// <summary>Gets the kind.</summary>
    public string Kind { get; init; } = string.Empty;

    /// <summary>Gets the sanitized statement.</summary>
    public string Sql { get; init; } = string.Empty;

    /// <summary>Gets the duration.</summary>
    public double DurationMs { get; init; }

    /// <summary>Gets the executions.</summary>
    public int ExecutionCount { get; init; }

    /// <summary>Gets the trace.</summary>
    public string? TraceId { get; init; }

    /// <summary>Gets the request that ran it.</summary>
    public string? Origin { get; init; }

    /// <summary>Gets the capture instant (UTC).</summary>
    public DateTime CapturedAt { get; init; }
}
