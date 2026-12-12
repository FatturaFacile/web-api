// <copyright file="GetWmsDashboardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.Dashboard;

/// <summary>
/// Reads the live WMS dashboard ("GET /api/v1/wms/dashboard").
/// </summary>
/// <param name="Days">The number of days to measure (1 to 90), as sent; 14 when empty.</param>
/// <param name="WarehouseId">The warehouse to keep, as sent.</param>
/// <param name="OperatingHours">The operating hours of a day (1 to 24), as sent; 16 when empty.</param>
public sealed record GetWmsDashboardQuery(string? Days, string? WarehouseId, string? OperatingHours) : IQuery<WmsDashboardDto>;
