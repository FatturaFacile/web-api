// <copyright file="EntryFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AnalyticalAccounting;

namespace FatturaFacile.Application.AnalyticalAccounting.Entries;

/// <summary>The filters of the list of entries (Laravel "EntryController@index"): exact matches on the header and drill-down on the dimensions of the lines.</summary>
/// <param name="EntryType">The entry type.</param>
/// <param name="PeriodKey">The period, as "yyyy-MM".</param>
/// <param name="SourceType">The kind of source document.</param>
/// <param name="SourceId">The source document.</param>
/// <param name="ApportionmentRunId">The apportionment run.</param>
/// <param name="GlJournalEntryId">The general ledger journal entry.</param>
/// <param name="InvoiceId">The invoice.</param>
/// <param name="CostCenterId">A cost center of at least one line.</param>
/// <param name="ProfitCenterId">A profit center of at least one line.</param>
/// <param name="ProjectId">A project of at least one line.</param>
/// <param name="ProductLineId">A product line of at least one line.</param>
public sealed record EntryFilter(
    string? EntryType = null,
    string? PeriodKey = null,
    string? SourceType = null,
    Guid? SourceId = null,
    Guid? ApportionmentRunId = null,
    Guid? GlJournalEntryId = null,
    Guid? InvoiceId = null,
    Guid? CostCenterId = null,
    Guid? ProfitCenterId = null,
    Guid? ProjectId = null,
    Guid? ProductLineId = null)
{
    /// <summary>Narrows the entries with the filters that were sent.</summary>
    /// <param name="query">The entries.</param>
    /// <param name="lines">The lines of the entries.</param>
    /// <returns>The narrowed entries.</returns>
    public IQueryable<AnalyticalEntry> Apply(IQueryable<AnalyticalEntry> query, IQueryable<AnalyticalEntryLine> lines)
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentNullException.ThrowIfNull(lines);
        var narrowed = query;
        if (!string.IsNullOrWhiteSpace(EntryType))
        {
            narrowed = narrowed.Where(e => e.EntryType == EntryType);
        }

        if (!string.IsNullOrWhiteSpace(PeriodKey))
        {
            narrowed = narrowed.Where(e => e.PeriodKey == PeriodKey);
        }

        if (!string.IsNullOrWhiteSpace(SourceType))
        {
            narrowed = narrowed.Where(e => e.SourceType == SourceType);
        }

        if (SourceId is { } source)
        {
            narrowed = narrowed.Where(e => e.SourceId == source);
        }

        if (ApportionmentRunId is { } run)
        {
            narrowed = narrowed.Where(e => e.ApportionmentRunId == run);
        }

        if (GlJournalEntryId is { } journal)
        {
            narrowed = narrowed.Where(e => e.GlJournalEntryId == journal);
        }

        if (InvoiceId is { } invoice)
        {
            narrowed = narrowed.Where(e => e.InvoiceId == invoice);
        }

        return ApplyDimensions(narrowed, lines);
    }

    private IQueryable<AnalyticalEntry> ApplyDimensions(IQueryable<AnalyticalEntry> query, IQueryable<AnalyticalEntryLine> lines)
    {
        var narrowed = query;
        if (CostCenterId is { } cost)
        {
            var ids = lines.Where(l => l.CostCenterId == cost).Select(l => l.AnalyticalEntryId);
            narrowed = narrowed.Where(e => ids.Contains(e.Id));
        }

        if (ProfitCenterId is { } profit)
        {
            var ids = lines.Where(l => l.ProfitCenterId == profit).Select(l => l.AnalyticalEntryId);
            narrowed = narrowed.Where(e => ids.Contains(e.Id));
        }

        if (ProjectId is { } project)
        {
            var ids = lines.Where(l => l.ProjectId == project).Select(l => l.AnalyticalEntryId);
            narrowed = narrowed.Where(e => ids.Contains(e.Id));
        }

        if (ProductLineId is { } productLine)
        {
            var ids = lines.Where(l => l.ProductLineId == productLine).Select(l => l.AnalyticalEntryId);
            narrowed = narrowed.Where(e => ids.Contains(e.Id));
        }

        return narrowed;
    }
}
