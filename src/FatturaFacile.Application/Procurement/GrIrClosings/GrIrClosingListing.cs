// <copyright file="GrIrClosingListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.GrIrClosings;

/// <summary>
/// The columns of the GR/IR closing grid.
/// </summary>
public static class GrIrClosingListing
{
    /// <summary>
    /// Gets the columns that can be sorted and filtered.
    /// </summary>
    public static GridColumnMap<GrIrClosingRun> Columns { get; } = new GridColumnMap<GrIrClosingRun>()
        .Add("id", r => r.Id)
        .Add("period_key", r => r.PeriodKey)
        .Add("period_end", r => r.PeriodEnd)
        .Add("status", r => r.Status)
        .Add("reversal_status", r => r.ReversalStatus)
        .Add("reversal_date", r => r.ReversalDate)
        .Add("accounting_standard", r => r.AccountingStandard)
        .Add("currency", r => r.Currency)
        .Add("line_count", r => r.LineCount)
        .Add("posted_at", r => r.PostedAt)
        .Add("created_at", r => r.CreatedAt);
}
