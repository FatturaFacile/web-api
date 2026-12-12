// <copyright file="RmaRateMetrics.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.RmaEngine.Analytics;

/// <summary>
/// The rates of one group (product, category or vendor) of the return rate analytics.
/// </summary>
/// <param name="UnitsSold">The units sold.</param>
/// <param name="ReturnedUnits">The returned units.</param>
/// <param name="ReturnRatePercent">The return rate, in percent.</param>
/// <param name="DefectiveRatePercent">The rate of defective returns, in percent.</param>
/// <param name="TransitDamageRatePercent">The rate of returns damaged in transit, in percent.</param>
/// <param name="RemorseRatePercent">The rate of returns by customer remorse, in percent.</param>
/// <param name="RefundAmount">The net refunds.</param>
/// <param name="RestockingFeeRecovered">The restocking fees recovered.</param>
public sealed record RmaRateMetrics(
    decimal UnitsSold,
    decimal ReturnedUnits,
    decimal ReturnRatePercent,
    decimal DefectiveRatePercent,
    decimal TransitDamageRatePercent,
    decimal RemorseRatePercent,
    decimal RefundAmount,
    decimal RestockingFeeRecovered);
