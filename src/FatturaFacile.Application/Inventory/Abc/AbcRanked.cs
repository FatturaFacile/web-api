// <copyright file="AbcRanked.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Abc;

/// <summary>
/// An item ranked by the Pareto classification.
/// </summary>
/// <param name="Id">The item.</param>
/// <param name="Value">The consumption value of the item.</param>
/// <param name="Rank">The rank, starting at 1.</param>
/// <param name="CumulativeShare">The cumulative share of the total consumption, in percent, with two decimals.</param>
/// <param name="AbcClass">The class: "A", "B" or "C".</param>
public sealed record AbcRanked(Guid Id, decimal Value, int Rank, decimal CumulativeShare, string AbcClass);
