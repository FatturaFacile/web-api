// <copyright file="AbcRunItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Abc;

/// <summary>
/// A ranked item of a stored ABC run.
/// </summary>
/// <param name="StockItemId">The stock item.</param>
/// <param name="Sku">The SKU of the item.</param>
/// <param name="Name">The name of the item.</param>
/// <param name="Rank">The rank.</param>
/// <param name="ConsumptionValue">The consumption value, two decimals.</param>
/// <param name="CumulativeShare">The cumulative share in percent, two decimals.</param>
/// <param name="AbcClass">The class.</param>
/// <param name="PreviousClass">The class before the run.</param>
/// <param name="IsManualOverride">Whether the class is a manual class.</param>
/// <param name="IsNewItem">Whether the item is new.</param>
public sealed record AbcRunItemDto(
    Guid StockItemId,
    string? Sku,
    string? Name,
    int Rank,
    string ConsumptionValue,
    string CumulativeShare,
    string AbcClass,
    string? PreviousClass,
    bool IsManualOverride,
    bool IsNewItem);
