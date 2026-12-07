// <copyright file="DimensionReportTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Reports;

/// <summary>
/// The totals of a dimension report.
/// </summary>
/// <param name="Revenue">The revenue with four decimals.</param>
/// <param name="Expenses">The cost of goods sold and the expenses with four decimals.</param>
/// <param name="NetResult">The revenue less the expenses, with four decimals.</param>
public sealed record DimensionReportTotalsDto(string Revenue, string Expenses, string NetResult);
