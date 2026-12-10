// <copyright file="AbcRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Abc;

/// <summary>
/// A stock item as classified by an ABC run (also the row of the on-demand classification response).
/// </summary>
/// <param name="StockItemId">The stock item.</param>
/// <param name="Sku">The SKU.</param>
/// <param name="Name">The name.</param>
/// <param name="ConsumptionValue">The consumption value in the period, two decimals.</param>
/// <param name="CumulativeShare">The cumulative share of the total consumption in percent, two decimals.</param>
/// <param name="AbcClass">The class given.</param>
/// <param name="Rank">The rank, starting at 1.</param>
/// <param name="PreviousClass">The class the item had before the run.</param>
/// <param name="IsManualOverride">Whether the class is a manual class that the run kept.</param>
/// <param name="IsNewItem">Whether the item is new and got the class of new items.</param>
public sealed record AbcRow(
    Guid StockItemId,
    string Sku,
    string Name,
    string ConsumptionValue,
    string CumulativeShare,
    string AbcClass,
    int Rank,
    string? PreviousClass,
    bool IsManualOverride,
    bool IsNewItem);
