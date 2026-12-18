// <copyright file="FinancialListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>The grid columns of the financial snapshots and of the cost ledger.</summary>
public static class FinancialListing
{
    /// <summary>Gets the columns of financial snapshots.</summary>
    public static GridColumnMap<PrjFinancialSnapshot> Snapshots { get; } = new GridColumnMap<PrjFinancialSnapshot>()
        .Add("id", x => x.Id)
        .Add("snapshot_date", x => x.SnapshotDate)
        .Add("budget_at_completion_bac", x => x.BudgetAtCompletion)
        .Add("earned_value_ev", x => x.EarnedValue)
        .Add("actual_cost_ac", x => x.ActualCost)
        .Add("snapshot_trigger", x => x.SnapshotTrigger);

    /// <summary>Gets the columns of ledger lines.</summary>
    public static GridColumnMap<PrjCostLedgerEntry> Ledger { get; } = new GridColumnMap<PrjCostLedgerEntry>()
        .Add("id", x => x.Id)
        .Add("posting_date", x => x.PostingDate)
        .Add("source_type", x => x.SourceType)
        .Add("base_currency_actual_amount", x => x.BaseCurrencyActualAmount)
        .Add("base_currency_committed_amount", x => x.BaseCurrencyCommittedAmount);
}
