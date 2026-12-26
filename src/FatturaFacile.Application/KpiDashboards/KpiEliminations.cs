// <copyright file="KpiEliminations.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>Intercompany amounts to subtract in a consolidated view, in the accounting currency.</summary>
/// <param name="Revenue">Revenue of the period.</param>
/// <param name="Cogs">Cost of goods of the period.</param>
/// <param name="Opex">Operating cost of the period.</param>
/// <param name="Balance">Receivable, and equally payable, at the end of the period.</param>
public sealed record KpiEliminations(decimal Revenue, decimal Cogs, decimal Opex, decimal Balance)
{
    /// <summary>Gets nothing to eliminate.</summary>
    public static KpiEliminations None { get; } = new(0m, 0m, 0m, 0m);
}
