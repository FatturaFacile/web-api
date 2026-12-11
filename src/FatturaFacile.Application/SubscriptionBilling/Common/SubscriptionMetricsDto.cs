// <copyright file="SubscriptionMetricsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// The SaaS metrics of the subscriptions: recurring revenue, its movements, churn, ARPA and LTV.
/// </summary>
/// <param name="AsOf">The day of the metrics.</param>
/// <param name="WindowStart">The first day (exclusive) of the window.</param>
/// <param name="WindowDays">The days of the window.</param>
/// <param name="CurrencyNote">A reminder that amounts of different currencies are summed.</param>
/// <param name="Mrr">The monthly recurring revenue of the active and past due subscriptions.</param>
/// <param name="Arr">The annual recurring revenue.</param>
/// <param name="ActiveSubscriptions">The active and past due subscriptions.</param>
/// <param name="TrialingSubscriptions">The subscriptions in trial.</param>
/// <param name="PayingCustomers">The customers with an active or past due subscription.</param>
/// <param name="StartingMrr">The monthly recurring revenue at the start of the window.</param>
/// <param name="MrrMovements">The movements of the window.</param>
/// <param name="NetNewMrr">The net movement of the window.</param>
/// <param name="CustomersLost">The customers lost in the window.</param>
/// <param name="CustomerChurnRate">The customers lost over the customers at the start.</param>
/// <param name="RevenueChurnRate">The churned and contracted revenue over the starting revenue.</param>
/// <param name="Arpa">The average revenue per paying customer.</param>
/// <param name="Ltv">The ARPA over the monthly churn, or <see langword="null"/> without churn.</param>
/// <param name="ChurnReasons">The cancellations of the window by reason.</param>
public sealed record SubscriptionMetricsDto(
    DateOnly AsOf,
    DateOnly WindowStart,
    int WindowDays,
    string CurrencyNote,
    decimal Mrr,
    decimal Arr,
    int ActiveSubscriptions,
    int TrialingSubscriptions,
    int PayingCustomers,
    decimal StartingMrr,
    MrrMovementsDto MrrMovements,
    decimal NetNewMrr,
    int CustomersLost,
    decimal CustomerChurnRate,
    decimal RevenueChurnRate,
    decimal Arpa,
    decimal? Ltv,
    IReadOnlyList<ChurnReasonDto> ChurnReasons);
