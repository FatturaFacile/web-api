// <copyright file="ListStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.BillsPortfolio;

/// <summary>
/// The lifecycle of a bank presentation list.
/// </summary>
public static class ListStatuses
{
    /// <summary>Draft: the effects are reserved.</summary>
    public const string Draft = "BOZZA";

    /// <summary>Presented to the bank.</summary>
    public const string Presented = "PRESENTATA";

    /// <summary>The bank credit was recorded.</summary>
    public const string Credited = "ACCREDITATA";

    /// <summary>No effect is open any more.</summary>
    public const string Closed = "CHIUSA";

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, Presented, Credited, Closed];
}
