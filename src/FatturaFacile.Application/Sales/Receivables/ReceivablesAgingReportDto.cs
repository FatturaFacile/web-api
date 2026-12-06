// <copyright file="ReceivablesAgingReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// The receivables aging report (Laravel "SalesReportService::receivablesAging").
/// </summary>
/// <param name="AsOf">The day of the report.</param>
/// <param name="Customers">The customers, the largest open amount first.</param>
/// <param name="Totals">The totals by currency.</param>
public sealed record ReceivablesAgingReportDto(
    DateOnly AsOf,
    IReadOnlyList<AgingReportCustomerDto> Customers,
    IReadOnlyList<AgingReportTotalDto> Totals);
