// <copyright file="SloObjective.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Observability;

/// <summary>The service level objective of a component (table "observability_slo_objectives").</summary>
public sealed class SloObjective : IEntity
{
    /// <summary>Gets or sets the identifier.</summary>
    public Guid Id { get; set; } = Guid.CreateVersion7();

    /// <summary>Gets or sets the component, one of <see cref="StatusComponents"/>.</summary>
    public string Component { get; set; } = string.Empty;

    /// <summary>Gets or sets the availability target in percent.</summary>
    public double AvailabilityTarget { get; set; }

    /// <summary>Gets or sets the latency target in milliseconds.</summary>
    public int LatencyTargetMs { get; set; }

    /// <summary>Gets or sets the share of requests that must be faster than the target, in percent.</summary>
    public double LatencyComplianceTarget { get; set; }

    /// <summary>Gets or sets the rolling window in days.</summary>
    public int WindowDays { get; set; }

    /// <summary>Gets or sets the last change (UTC).</summary>
    public DateTime UpdatedAt { get; set; }

    /// <inheritdoc/>
    public void EnsureIdentity()
    {
        if (Id == Guid.Empty)
        {
            Id = Guid.CreateVersion7();
        }
    }
}
