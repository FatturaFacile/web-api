// <copyright file="SubscriptionGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.SubscriptionBilling;

namespace FatturaFacile.Application.SubscriptionBilling.Subscriptions;

/// <summary>
/// The columns of the subscriptions grid.
/// </summary>
public static class SubscriptionGridColumns
{
    /// <summary>Gets the columns a client can sort, filter and group by.</summary>
    public static GridColumnMap<Subscription> Map { get; } = new GridColumnMap<Subscription>()
        .Add("id", s => s.Id)
        .Add("subscription_number", s => s.SubscriptionNumber)
        .Add("name", s => s.Name)
        .Add("customer_id", s => s.CustomerId)
        .Add("plan_id", s => s.PlanId)
        .Add("status", s => s.Status)
        .Add("start_date", s => s.StartDate)
        .Add("current_period_end", s => s.CurrentPeriodEnd)
        .Add("term_end_date", s => s.TermEndDate)
        .Add("payment_method", s => s.PaymentMethod)
        .Add("currency", s => s.Currency)
        .Add("mrr", s => s.Mrr)
        .Add("arr", s => s.Arr)
        .Add("created_at", s => s.CreatedAt);
}
