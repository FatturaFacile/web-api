// <copyright file="QualityOutcomes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.GoodsReceiving;

/// <summary>
/// The outcome of the incoming inspection of a quarantined line.
/// </summary>
public static class QualityOutcomes
{
    /// <summary>The goods move from quarantine to the receiving location.</summary>
    public const string Approve = "approve";

    /// <summary>The goods move to the secondary location chosen for downgraded goods.</summary>
    public const string Downgrade = "downgrade";

    /// <summary>The goods stay in quarantine, flagged for the supplier return.</summary>
    public const string RejectReturn = "reject_return";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Approve, Downgrade, RejectReturn];
}
