// <copyright file="LedgerEntryListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Controlling;

namespace FatturaFacile.Application.Controlling.Ledger;

/// <summary>The columns of the analytical ledger the grid can sort, filter and group by.</summary>
public static class LedgerEntryListing
{
    /// <summary>Gets the columns of the list.</summary>
    public static GridColumnMap<ControllingLedgerEntry> Columns { get; } = new GridColumnMap<ControllingLedgerEntry>()
        .Add("id", e => e.Id)
        .Add("posting_date", e => e.PostingDate)
        .Add("fiscal_year", e => e.FiscalYear)
        .Add("fiscal_month", e => e.FiscalMonth)
        .Add("source_type", e => e.SourceType)
        .Add("account_code", e => e.AccountCode)
        .Add("nature_type", e => e.NatureType)
        .Add("cost_center_id", e => e.CostCenterId)
        .Add("job_id", e => e.JobId)
        .Add("amount", e => e.Amount)
        .Add("quantity", e => e.Quantity)
        .Add("description", e => e.Description);
}
