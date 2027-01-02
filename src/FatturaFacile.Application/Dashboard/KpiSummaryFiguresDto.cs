// <copyright file="KpiSummaryFiguresDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Dashboard;

/// <summary>
/// The headline figures of the sales invoices.
/// </summary>
/// <param name="TotalRevenue">The gross of the paid invoices plus what was collected on the partially paid ones.</param>
/// <param name="TotalUnpaid">What is still to be collected on unpaid and partially paid invoices.</param>
/// <param name="InvoicesCount">The number of invoices.</param>
/// <param name="ActiveCurrency">The default currency of the company.</param>
public sealed record KpiSummaryFiguresDto(decimal TotalRevenue, decimal TotalUnpaid, int InvoicesCount, string ActiveCurrency);
