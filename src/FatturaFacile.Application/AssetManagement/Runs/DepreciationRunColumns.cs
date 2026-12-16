// <copyright file="DepreciationRunColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.AssetManagement;

namespace FatturaFacile.Application.AssetManagement.Runs;

/// <summary>The grid columns of the depreciation runs.</summary>
public static class DepreciationRunColumns
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<DepreciationRun> Map { get; } = new GridColumnMap<DepreciationRun>()
        .Add("id", r => r.Id)
        .Add("run_number", r => r.RunNumber)
        .Add("period_code", r => r.PeriodCode)
        .Add("period_type", r => r.PeriodType)
        .Add("ledger_type", r => r.LedgerType)
        .Add("assets_processed_count", r => r.AssetsProcessedCount)
        .Add("status", r => r.Status)
        .Add("executed_at", r => r.ExecutedAt)
        .Add("posted_at", r => r.PostedAt);
}
