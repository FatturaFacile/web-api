// <copyright file="BillingRunGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.SubscriptionBilling;

namespace FatturaFacile.Application.SubscriptionBilling.BillingRuns;

/// <summary>
/// The columns of the billing runs grid.
/// </summary>
public static class BillingRunGridColumns
{
    /// <summary>Gets the columns a client can sort, filter and group by.</summary>
    public static GridColumnMap<SubscriptionBillingRun> Map { get; } = new GridColumnMap<SubscriptionBillingRun>()
        .Add("id", r => r.Id)
        .Add("run_number", r => r.RunNumber)
        .Add("period_start", r => r.PeriodStart)
        .Add("period_end", r => r.PeriodEnd)
        .Add("execution_date", r => r.ExecutionDate)
        .Add("status", r => r.Status)
        .Add("total_invoiced_amount", r => r.TotalInvoicedAmount)
        .Add("created_at", r => r.CreatedAt);
}
