// <copyright file="RunListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.AnalyticalAccounting;

namespace FatturaFacile.Application.AnalyticalAccounting.Runs;

/// <summary>The columns of the list of runs the grid can sort, filter and group by.</summary>
public static class RunListing
{
    /// <summary>Gets the columns of the list.</summary>
    public static GridColumnMap<ApportionmentRun> Columns { get; } = new GridColumnMap<ApportionmentRun>()
        .Add("id", r => r.Id)
        .Add("apportionment_schedule_id", r => r.ApportionmentScheduleId)
        .Add("period_key", r => r.PeriodKey)
        .Add("period_start", r => r.PeriodStart)
        .Add("period_end", r => r.PeriodEnd)
        .Add("status", r => r.Status)
        .Add("total_pool", r => r.TotalPool)
        .Add("total_allocated", r => r.TotalAllocated)
        .Add("total_unallocated", r => r.TotalUnallocated)
        .Add("consolidated_at", r => r.ConsolidatedAt)
        .Add("reversed_at", r => r.ReversedAt);
}
