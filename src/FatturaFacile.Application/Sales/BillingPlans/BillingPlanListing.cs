// <copyright file="BillingPlanListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.BillingPlans;

/// <summary>
/// The columns a billing plan grid can filter and sort on.
/// </summary>
public static class BillingPlanListing
{
    /// <summary>
    /// Gets the column map of the billing plan grid.
    /// </summary>
    public static GridColumnMap<BillingSchedule> Columns { get; } = new GridColumnMap<BillingSchedule>()
        .Add("id", p => p.Id)
        .Add("schedule_number", p => p.ScheduleNumber)
        .Add("sales_order_id", p => p.SalesOrderId)
        .Add("customer_id", p => p.CustomerId)
        .Add("status", p => p.Status)
        .Add("currency", p => p.Currency)
        .Add("total_amount", p => p.TotalAmount)
        .Add("billed_amount", p => p.BilledAmount)
        .Add("remaining_amount", p => p.RemainingAmount)
        .Add("start_date", p => p.StartDate)
        .Add("end_date", p => p.EndDate)
        .Add("next_billing_date", p => p.NextBillingDate)
        .Add("created_at", p => p.CreatedAt);
}
