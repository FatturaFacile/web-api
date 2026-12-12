// <copyright file="RmaRateTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.RmaEngine.Analytics;

/// <summary>
/// The totals of the return rate analytics.
/// </summary>
/// <param name="RmaCount">The returns of the period.</param>
/// <param name="ReturnedUnits">The returned units.</param>
/// <param name="RefundAmount">The net refunds.</param>
/// <param name="RestockingFeeRecovered">The restocking fees recovered.</param>
/// <param name="WriteOffUnits">The units written off.</param>
/// <param name="UnitsSold">The units sold in the period.</param>
/// <param name="ReturnRatePercent">The returned units over the sold ones, in percent.</param>
public sealed record RmaRateTotalsDto(
    int RmaCount,
    decimal ReturnedUnits,
    decimal RefundAmount,
    decimal RestockingFeeRecovered,
    decimal WriteOffUnits,
    decimal UnitsSold,
    decimal ReturnRatePercent);
