// <copyright file="MrpRunKpisDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MrpPlanning.Runs;

/// <summary>The indicators of a run.</summary>
public sealed record MrpRunKpisDto
{
    /// <summary>Gets the proposals.</summary>
    public int ProposalsTotal { get; init; }

    /// <summary>Gets the counts by type.</summary>
    public IReadOnlyDictionary<string, int> ByType { get; init; } = new Dictionary<string, int>(StringComparer.Ordinal);

    /// <summary>Gets the counts by status.</summary>
    public IReadOnlyDictionary<string, int> ByStatus { get; init; } = new Dictionary<string, int>(StringComparer.Ordinal);

    /// <summary>Gets the counts by exception.</summary>
    public IReadOnlyDictionary<string, int> ByException { get; init; } = new Dictionary<string, int>(StringComparer.Ordinal);

    /// <summary>Gets the day buckets.</summary>
    public int CapacityBuckets { get; init; }

    /// <summary>Gets the overloaded buckets.</summary>
    public int OverloadedBuckets { get; init; }

    /// <summary>Gets the overloaded work centers.</summary>
    public int OverloadedWorkCenters { get; init; }

    /// <summary>Gets the highest load.</summary>
    public decimal MaxLoadPercentage { get; init; }

    /// <summary>Gets the duration.</summary>
    public int? ExecutionDurationMs { get; init; }
}
