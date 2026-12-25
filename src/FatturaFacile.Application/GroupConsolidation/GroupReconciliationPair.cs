// <copyright file="GroupReconciliationPair.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>The reconciliation of a pair of reciprocal balances.</summary>
public sealed record GroupReconciliationPair
{
    /// <summary>Gets the tag of the first side.</summary>
    public required string Kind { get; init; }

    /// <summary>Gets the first entity.</summary>
    public required Guid NodeAId { get; init; }

    /// <summary>Gets the second entity.</summary>
    public required Guid NodeBId { get; init; }

    /// <summary>Gets the name of the first entity.</summary>
    public required string NodeAName { get; init; }

    /// <summary>Gets the name of the second entity.</summary>
    public required string NodeBName { get; init; }

    /// <summary>Gets the first amount.</summary>
    public required decimal AmountA { get; init; }

    /// <summary>Gets the second amount.</summary>
    public required decimal AmountB { get; init; }

    /// <summary>Gets the difference.</summary>
    public required decimal Difference { get; init; }

    /// <summary>Gets the amount in transit.</summary>
    public required decimal InTransit { get; init; }

    /// <summary>Gets the tolerated difference.</summary>
    public required decimal FxDifference { get; init; }

    /// <summary>Gets the unresolved difference.</summary>
    public required decimal Residual { get; init; }

    /// <summary>Gets the status.</summary>
    public required string Status { get; init; }
}
