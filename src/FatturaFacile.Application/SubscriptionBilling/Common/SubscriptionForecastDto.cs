// <copyright file="SubscriptionForecastDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// The net amounts the live subscriptions will invoice in the coming months at their current prices.
/// </summary>
/// <param name="CurrentMrr">The monthly recurring revenue now.</param>
/// <param name="CurrentArr">The annual recurring revenue now.</param>
/// <param name="ForecastMonths">The months forecast.</param>
/// <param name="ProjectedCashInflow">The sum of the months.</param>
/// <param name="MonthlyBreakdown">The amount of each month, keyed by "yyyy-MM".</param>
public sealed record SubscriptionForecastDto(decimal CurrentMrr, decimal CurrentArr, int ForecastMonths, decimal ProjectedCashInflow, IReadOnlyDictionary<string, decimal> MonthlyBreakdown);
