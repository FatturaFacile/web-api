// <copyright file="InventoryCountAccuracyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// The count accuracy of the inventory KPIs: how many counted lines matched the system quantity.
/// </summary>
/// <param name="CountedLines">The lines counted in the period.</param>
/// <param name="ExactLines">The counted lines without a discrepancy.</param>
/// <param name="AccuracyPercent">The share of exact lines in percent, or <see langword="null"/> when nothing was counted.</param>
/// <param name="AbsoluteDifferenceValue">The sum of the absolute value differences of the counted lines.</param>
public sealed record InventoryCountAccuracyDto(int CountedLines, int ExactLines, decimal? AccuracyPercent, decimal AbsoluteDifferenceValue);
