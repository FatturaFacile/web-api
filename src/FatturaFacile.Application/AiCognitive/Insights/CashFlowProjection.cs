// <copyright file="CashFlowProjection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiCognitive.Insights;

/// <summary>
/// The cash flow projection with its confidence bands, as the forecasting module computes it.
/// </summary>
/// <param name="RunId">The identifier of the forecast run the series comes from.</param>
/// <param name="Currency">The currency of the balances.</param>
/// <param name="HorizonDays">The days the projection covers.</param>
/// <param name="Dates">The day of each point, as yyyy-MM-dd.</param>
/// <param name="P10">The pessimistic balance (10th percentile) of each day.</param>
/// <param name="P50">The expected balance (median) of each day.</param>
/// <param name="P90">The optimistic balance (90th percentile) of each day.</param>
public sealed record CashFlowProjection(
    string RunId,
    string Currency,
    int HorizonDays,
    IReadOnlyList<string> Dates,
    IReadOnlyList<decimal> P10,
    IReadOnlyList<decimal> P50,
    IReadOnlyList<decimal> P90);
