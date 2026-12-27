// <copyright file="SlowQueryCapture.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Observability;

/// <summary>A slow or repeated SQL statement captured by the profiler (table "observability_slow_queries"). Platform diagnostics: not filtered by tenant.</summary>
public sealed class SlowQueryCapture : IEntity
{
    /// <summary>Gets or sets the identifier.</summary>
    public Guid Id { get; set; } = Guid.CreateVersion7();

    /// <summary>Gets or sets the company of the request, if any.</summary>
    public Guid? TenantId { get; set; }

    /// <summary>Gets or sets the kind, one of <see cref="SlowQueryKinds"/>.</summary>
    public string Kind { get; set; } = SlowQueryKinds.Slow;

    /// <summary>Gets or sets the fingerprint of the normalized statement.</summary>
    public string Fingerprint { get; set; } = string.Empty;

    /// <summary>Gets or sets the normalized and redacted statement.</summary>
    public string SqlText { get; set; } = string.Empty;

    /// <summary>Gets or sets the duration in milliseconds.</summary>
    public double DurationMs { get; set; }

    /// <summary>Gets or sets the executions within the request.</summary>
    public int ExecutionCount { get; set; }

    /// <summary>Gets or sets the database provider.</summary>
    public string? ConnectionName { get; set; }

    /// <summary>Gets or sets the trace identifier.</summary>
    public string? TraceId { get; set; }

    /// <summary>Gets or sets the origin kind.</summary>
    public string? OriginType { get; set; }

    /// <summary>Gets or sets the origin, such as the route.</summary>
    public string? Origin { get; set; }

    /// <summary>Gets or sets the plan status, one of <see cref="PlanStatuses"/>.</summary>
    public string PlanStatus { get; set; } = PlanStatuses.Skipped;

    /// <summary>Gets or sets the sanitized execution plan as JSON.</summary>
    public string? PlanJson { get; set; }

    /// <summary>Gets or sets the suggested indexes as JSON.</summary>
    public string? SuggestedIndexesJson { get; set; }

    /// <summary>Gets or sets the capture instant (UTC).</summary>
    public DateTime CapturedAt { get; set; }

    /// <inheritdoc/>
    public void EnsureIdentity()
    {
        if (Id == Guid.Empty)
        {
            Id = Guid.CreateVersion7();
        }
    }
}
