// <copyright file="TreasuryKpisDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.Kpis;

/// <summary>
/// The treasury KPIs of one currency at a day, over the period that ends on it. A ratio whose denominator is zero is
/// <see langword="null"/>, never estimated.
/// </summary>
/// <param name="AsOf">The day.</param>
/// <param name="PeriodFrom">The first day of the period.</param>
/// <param name="PeriodDays">The days of the period.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Sales">The gross sales of the period, credit notes deducted.</param>
/// <param name="Purchases">The gross purchases of the period, credit notes deducted.</param>
/// <param name="OpenReceivables">The open balance of the customer invoices.</param>
/// <param name="OverdueReceivables">The part of the open receivables past their due date.</param>
/// <param name="OpenPayables">The open balance of the supplier invoices.</param>
/// <param name="OverduePayables">The part of the open payables past their due date.</param>
/// <param name="Cash">The cash of the active bank accounts and cash registers.</param>
/// <param name="NetLiquidity">The cash plus the receivables minus the payables.</param>
/// <param name="QuickRatio">The cash plus the receivables over the payables.</param>
/// <param name="DsoDays">The days sales outstanding.</param>
/// <param name="DpoDays">The days payables outstanding.</param>
/// <param name="DioDays">The days inventory outstanding: not derived here, always <see langword="null"/>.</param>
/// <param name="CashConversionCycleDays">The days sales outstanding minus the days payables outstanding.</param>
/// <param name="IncludesInventory">Whether the cycle includes the inventory days: always <see langword="false"/>.</param>
public sealed record TreasuryKpisDto(
    DateOnly AsOf,
    DateOnly PeriodFrom,
    int PeriodDays,
    string Currency,
    decimal Sales,
    decimal Purchases,
    decimal OpenReceivables,
    decimal OverdueReceivables,
    decimal OpenPayables,
    decimal OverduePayables,
    decimal Cash,
    decimal NetLiquidity,
    decimal? QuickRatio,
    decimal? DsoDays,
    decimal? DpoDays,
    decimal? DioDays,
    decimal? CashConversionCycleDays,
    bool IncludesInventory);
