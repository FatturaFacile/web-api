// <copyright file="ValuationSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// The valuation of the stock on hand now, per active item (the legacy "StockValuationController::summary").
/// </summary>
/// <param name="ValuationMethod">The method that was asked for, or "effective" when every item used its own.</param>
/// <param name="WarehouseId">The warehouse the summary is limited to.</param>
/// <param name="TotalValuation">The total value.</param>
/// <param name="ItemsCount">The number of active items listed.</param>
/// <param name="Items">The items, ordered by SKU.</param>
public sealed record ValuationSummaryDto(string ValuationMethod, Guid? WarehouseId, decimal TotalValuation, int ItemsCount, IReadOnlyList<ValuationSummaryItemDto> Items);
