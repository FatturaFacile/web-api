// <copyright file="RecoveryStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.BillsPortfolio;

/// <summary>
/// The recovery of a protest case (Laravel "RecoveryStatus") and the moves it allows.
/// </summary>
public static class RecoveryStatuses
{
    /// <summary>Open.</summary>
    public const string Open = "APERTO";

    /// <summary>Costs charged back to the customer.</summary>
    public const string Recharged = "RIADDEBITATO";

    /// <summary>In legal recovery.</summary>
    public const string Legal = "IN_RECUPERO_LEGALE";

    /// <summary>Closed.</summary>
    public const string Closed = "CHIUSO";

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [Open, Recharged, Legal, Closed];

    /// <summary>Tells whether a case may move between two statuses.</summary>
    /// <param name="from">The current status.</param>
    /// <param name="to">The wanted status.</param>
    /// <returns><see langword="true"/> when allowed.</returns>
    public static bool CanMove(string from, string to) => from switch
    {
        Open => new[] { Recharged, Legal, Closed }.Contains(to, StringComparer.Ordinal),
        Recharged => new[] { Legal, Closed }.Contains(to, StringComparer.Ordinal),
        Legal => string.Equals(to, Closed, StringComparison.Ordinal),
        _ => false,
    };
}
