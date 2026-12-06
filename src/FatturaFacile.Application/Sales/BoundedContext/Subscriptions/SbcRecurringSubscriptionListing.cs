// <copyright file="SbcRecurringSubscriptionListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Sales.BoundedContext;

namespace FatturaFacile.Application.Sales.BoundedContext.Subscriptions;

/// <summary>
/// Listing rules of the recurring subscription records: the grid columns and the order.
/// </summary>
public sealed class SbcRecurringSubscriptionListing : ISbcListing<SbcRecurringSubscription>
{
    /// <summary>
    /// Gets the grid columns.
    /// </summary>
    public static GridColumnMap<SbcRecurringSubscription> Columns { get; } = new GridColumnMap<SbcRecurringSubscription>()
        .Add("id", e => e.Id)
        .Add("dossier_id", e => e.DossierId)
        .Add("contract_code", e => e.ContractCode)
        .Add("plan_name", e => e.PlanName)
        .Add("billing_cycle", e => e.BillingCycle)
        .Add("currency", e => e.Currency)
        .Add("base_recurring_amount", e => e.BaseRecurringAmount)
        .Add("pro_rata_adjustment_amount", e => e.ProRataAdjustmentAmount)
        .Add("indexation_type", e => e.IndexationType)
        .Add("last_index_rate_pct", e => e.LastIndexRatePct)
        .Add("revalued_amount", e => e.RevaluedAmount)
        .Add("mrr_amount", e => e.MrrAmount)
        .Add("arr_amount", e => e.ArrAmount)
        .Add("lifecycle_status", e => e.LifecycleStatus)
        .Add("churn_reason", e => e.ChurnReason)
        .Add("next_billing_date", e => e.NextBillingDate)
        .Add("created_at", e => e.CreatedAt);

    /// <inheritdoc/>
    public static IOrderedQueryable<SbcRecurringSubscription> Order(IQueryable<SbcRecurringSubscription> query) =>
        query.OrderByDescending(e => e.CreatedAt).ThenBy(e => e.Id);
}
