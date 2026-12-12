// <copyright file="WorkingCapitalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Treasury.Liquidity;

/// <summary>
/// The working capital of the tenant at a day (Laravel "WorkingCapitalMetric").
/// </summary>
/// <param name="Id">The metric.</param>
/// <param name="CompanyId">The company asked for, if any.</param>
/// <param name="MetricDate">The day.</param>
/// <param name="AccountsReceivableTotal">The open customer receivables.</param>
/// <param name="AccountsPayableTotal">The open supplier payables.</param>
/// <param name="InventoryValuationTotal">The inventory valuation (not derived: zero).</param>
/// <param name="Trailing12MRevenue">The sales of the last 12 months.</param>
/// <param name="Trailing12MCogs">The purchases of the last 12 months.</param>
/// <param name="DsoDays">The days sales outstanding.</param>
/// <param name="DpoDays">The days payables outstanding.</param>
/// <param name="DioDays">The days inventory outstanding (not derived: zero).</param>
/// <param name="CashConversionCycleDays">The cash conversion cycle in days.</param>
/// <param name="CurrentRatio">The current ratio.</param>
/// <param name="QuickRatio">The quick ratio.</param>
/// <param name="CreatedAt">When the metric was first calculated.</param>
/// <param name="UpdatedAt">When the metric was last calculated.</param>
public sealed record WorkingCapitalDto(
    Guid Id,
    Guid? CompanyId,
    DateOnly MetricDate,
    decimal AccountsReceivableTotal,
    decimal AccountsPayableTotal,
    decimal InventoryValuationTotal,
    [property: JsonPropertyName("trailing_12m_revenue")] decimal Trailing12MRevenue,
    [property: JsonPropertyName("trailing_12m_cogs")] decimal Trailing12MCogs,
    decimal DsoDays,
    decimal DpoDays,
    decimal DioDays,
    decimal CashConversionCycleDays,
    decimal CurrentRatio,
    decimal QuickRatio,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
