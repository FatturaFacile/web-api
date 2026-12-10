// <copyright file="BillingRunGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.RecurringContracts;

namespace FatturaFacile.Application.RecurringContracts.Billing;

/// <summary>
/// The columns of the billing run grid.
/// </summary>
public static class BillingRunGridColumns
{
    /// <summary>Gets the columns a client can sort, filter and group by.</summary>
    public static GridColumnMap<BillingRun> Map { get; } = new GridColumnMap<BillingRun>()
        .Add("id", r => r.Id)
        .Add("run_type", r => r.RunType)
        .Add("target_date", r => r.TargetDate)
        .Add("status", r => r.Status)
        .Add("contracts_processed", r => r.ContractsProcessed)
        .Add("invoices_generated", r => r.InvoicesGenerated)
        .Add("total_amount", r => r.TotalAmount)
        .Add("started_at", r => r.StartedAt)
        .Add("finished_at", r => r.FinishedAt)
        .Add("created_at", r => r.CreatedAt);
}
