// <copyright file="AccrualBases.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AgentCommissions;

/// <summary>
/// The moment a commission accrues.
/// </summary>
public static class AccrualBases
{
    /// <summary>Longest stored value.</summary>
    public const int MaxLength = 20;

    /// <summary>When the invoice is issued.</summary>
    public const string Invoiced = "invoiced";

    /// <summary>When the invoice is collected and the collection is reconciled with the bank.</summary>
    public const string Collected = "collected";

    /// <summary>Gets every basis.</summary>
    public static IReadOnlyList<string> All { get; } = [Invoiced, Collected];
}
