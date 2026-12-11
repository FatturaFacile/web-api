// <copyright file="SubscriptionPlanGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.SubscriptionBilling;

namespace FatturaFacile.Application.SubscriptionBilling.Plans;

/// <summary>
/// The columns of the plans grid.
/// </summary>
public static class SubscriptionPlanGridColumns
{
    /// <summary>Gets the columns a client can sort, filter and group by.</summary>
    public static GridColumnMap<SubscriptionPlan> Map { get; } = new GridColumnMap<SubscriptionPlan>()
        .Add("id", p => p.Id)
        .Add("plan_code", p => p.PlanCode)
        .Add("name", p => p.Name)
        .Add("billing_interval", p => p.BillingInterval)
        .Add("interval_count", p => p.IntervalCount)
        .Add("billing_alignment", p => p.BillingAlignment)
        .Add("pricing_model", p => p.PricingModel)
        .Add("currency", p => p.Currency)
        .Add("setup_fee", p => p.SetupFee)
        .Add("base_price", p => p.BasePrice)
        .Add("tax_rate", p => p.TaxRate)
        .Add("trial_period_days", p => p.TrialPeriodDays)
        .Add("is_active", p => p.IsActive)
        .Add("created_at", p => p.CreatedAt);
}
