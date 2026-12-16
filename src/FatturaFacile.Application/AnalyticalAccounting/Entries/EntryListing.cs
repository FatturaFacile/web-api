// <copyright file="EntryListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.AnalyticalAccounting;

namespace FatturaFacile.Application.AnalyticalAccounting.Entries;

/// <summary>The columns of the list of entries the grid can sort, filter and group by.</summary>
public static class EntryListing
{
    /// <summary>Gets the columns of the list.</summary>
    public static GridColumnMap<AnalyticalEntry> Columns { get; } = new GridColumnMap<AnalyticalEntry>()
        .Add("id", e => e.Id)
        .Add("entry_type", e => e.EntryType)
        .Add("posting_date", e => e.PostingDate)
        .Add("period_key", e => e.PeriodKey)
        .Add("currency", e => e.Currency)
        .Add("description", e => e.Description)
        .Add("source_type", e => e.SourceType)
        .Add("source_id", e => e.SourceId)
        .Add("gl_journal_entry_id", e => e.GlJournalEntryId)
        .Add("invoice_id", e => e.InvoiceId)
        .Add("apportionment_run_id", e => e.ApportionmentRunId)
        .Add("is_reversed", e => e.IsReversed);
}
