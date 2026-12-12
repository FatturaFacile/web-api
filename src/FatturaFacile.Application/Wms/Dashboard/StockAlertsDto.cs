// <copyright file="StockAlertsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Dashboard;

/// <summary>
/// The stock alerts of the dashboard: low stock, expiring lots and quarantined stock.
/// </summary>
/// <param name="Totals">The totals.</param>
/// <param name="LowStock">The items at or below their reorder point, most urgent first.</param>
/// <param name="ExpiringLots">The lots about to expire, soonest first.</param>
/// <param name="Quarantined">The quarantined stock.</param>
public sealed record StockAlertsDto(StockAlertTotalsDto Totals, IReadOnlyList<LowStockRowDto> LowStock, IReadOnlyList<ExpiringLotDto> ExpiringLots, IReadOnlyList<QuarantinedStockDto> Quarantined);
