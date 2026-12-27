// <copyright file="SlowQueryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Observability;

/// <summary>A slow or repeated statement of the window.</summary>
public sealed record SlowQueryDto
{
    /// <summary>Gets the fingerprint.</summary>
    public required string Fingerprint { get; init; }

    /// <summary>Gets the statement.</summary>
    public required string Sql { get; init; }

    /// <summary>Gets the kind.</summary>
    public required string Kind { get; init; }

    /// <summary>Gets the executions.</summary>
    public int Executions { get; init; }

    /// <summary>Gets the average duration.</summary>
    public double AvgMs { get; init; }

    /// <summary>Gets the longest duration.</summary>
    public double MaxMs { get; init; }

    /// <summary>Gets the latest capture.</summary>
    public DateTime LastCapturedAt { get; init; }

    /// <summary>Gets the company of the worst capture.</summary>
    public Guid? TenantId { get; init; }

    /// <summary>Gets the trace of the worst capture.</summary>
    public string? TraceId { get; init; }

    /// <summary>Gets the origin kind.</summary>
    public string? OriginType { get; init; }

    /// <summary>Gets the origin.</summary>
    public string? Origin { get; init; }

    /// <summary>Gets a value indicating whether the statement was repeated within one request.</summary>
    public bool NPlusOne { get; init; }

    /// <summary>Gets the most executions within one request.</summary>
    public int NPlusOneCount { get; init; }

    /// <summary>Gets the plan status.</summary>
    public required string PlanStatus { get; init; }

    /// <summary>Gets the plan.</summary>
    public JsonElement? Plan { get; init; }

    /// <summary>Gets the suggested indexes.</summary>
    public required IReadOnlyList<IndexSuggestionDto> SuggestedIndexes { get; init; }
}
