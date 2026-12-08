// <copyright file="TaxWithholdingReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Tax;

/// <summary>
/// The yearly withholding report.
/// </summary>
/// <param name="Year">The year.</param>
/// <param name="Suppliers">The rows by supplier and reason.</param>
/// <param name="Totals">The totals.</param>
/// <param name="UnpaidWithholdings">The withholdings of invoices not paid yet, outside the totals.</param>
public sealed record TaxWithholdingReportDto(
    int Year,
    IReadOnlyList<TaxWithholdingSupplierDto> Suppliers,
    TaxWithholdingTotalsDto Totals,
    IReadOnlyList<TaxUnpaidWithholdingDto> UnpaidWithholdings);
