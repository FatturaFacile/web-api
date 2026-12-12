// <copyright file="StockAlertTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Dashboard;

/// <summary>
/// The totals of the stock alerts of the dashboard.
/// </summary>
/// <param name="LowStock">The items at or below their reorder point.</param>
/// <param name="Critical">The low stock items at or below their minimum level.</param>
/// <param name="ExpiringLots">The lots that expire within the horizon.</param>
/// <param name="ExpiredLots">The lots already expired.</param>
/// <param name="Quarantined">The items held in quarantine.</param>
public sealed record StockAlertTotalsDto(int LowStock, int Critical, int ExpiringLots, int ExpiredLots, int Quarantined);
