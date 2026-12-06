// <copyright file="ReceivablesDashboardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// The receivables dashboard (Laravel "ReceivablesDashboardService::summary").
/// </summary>
/// <param name="AsOf">The day of the dashboard.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Kpis">The key figures.</param>
/// <param name="Aging">The aging.</param>
/// <param name="Blocked">The blocked customers.</param>
public sealed record ReceivablesDashboardDto(
    DateOnly AsOf,
    string Currency,
    ReceivablesKpisDto Kpis,
    ReceivablesAgingDto Aging,
    IReadOnlyList<BlockedCustomerDto> Blocked);
