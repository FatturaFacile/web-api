// <copyright file="DepreciationScheduleColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.AssetManagement;

namespace FatturaFacile.Application.AssetManagement.Depreciation;

/// <summary>The grid columns of the depreciation schedules.</summary>
public static class DepreciationScheduleColumns
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<DepreciationSchedule> Map { get; } = new GridColumnMap<DepreciationSchedule>()
        .Add("id", s => s.Id)
        .Add("run_id", s => s.RunId)
        .Add("ledger_type", s => s.LedgerType)
        .Add("period_code", s => s.PeriodCode)
        .Add("period_type", s => s.PeriodType)
        .Add("depreciation_method", s => s.DepreciationMethod)
        .Add("status", s => s.Status)
        .Add("journal_entry_id", s => s.JournalEntryId)
        .Add("calculated_at", s => s.CalculatedAt)
        .Add("posted_at", s => s.PostedAt);
}
