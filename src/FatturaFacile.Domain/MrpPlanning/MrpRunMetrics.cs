// <copyright file="MrpRunMetrics.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.MrpPlanning;

/// <summary>The figures of a run.</summary>
public sealed record MrpRunMetrics
{
    /// <summary>Gets the number of items planned.</summary>
    public int ItemsPlanned { get; init; }

    /// <summary>Gets the deepest low-level code.</summary>
    public int MaxLowLevelCode { get; init; }

    /// <summary>Gets the number of proposals.</summary>
    public int ProposalsTotal { get; init; }

    /// <summary>Gets the proposals by type.</summary>
    public IReadOnlyDictionary<string, int> ProposalsByType { get; init; } = new Dictionary<string, int>(StringComparer.Ordinal);

    /// <summary>Gets the exceptions by code.</summary>
    public IReadOnlyDictionary<string, int> ExceptionsByCode { get; init; } = new Dictionary<string, int>(StringComparer.Ordinal);

    /// <summary>Gets the number of overloaded day buckets.</summary>
    public int OverloadedBuckets { get; init; }

    /// <summary>Gets the highest load in percent.</summary>
    public decimal MaxLoadPercentage { get; init; }

    /// <summary>Gets the proposals a net change run kept.</summary>
    public int KeptProposals { get; init; }

    /// <summary>Gets the firm proposals carried into the run.</summary>
    public int FirmCarriedOver { get; init; }
}
