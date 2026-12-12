// <copyright file="QuarantinedStockDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Dashboard;

/// <summary>
/// Stock of an item (and lot) held in a quarantine bin or in a quarantined lot.
/// </summary>
/// <param name="StockItemId">The item.</param>
/// <param name="Sku">The SKU.</param>
/// <param name="Name">The name.</param>
/// <param name="LotId">The lot, when the stock is lot tracked.</param>
/// <param name="LotNumber">The lot number.</param>
/// <param name="Reason">Why the lot is in quarantine.</param>
/// <param name="Since">When the lot was quarantined.</param>
/// <param name="Bins">The codes of the bins that hold it.</param>
/// <param name="Quantity">The quantity on hand, four decimals.</param>
public sealed record QuarantinedStockDto(Guid StockItemId, string Sku, string Name, Guid? LotId, string? LotNumber, string? Reason, DateTime? Since, IReadOnlyList<string> Bins, string Quantity);
