// <copyright file="ReportLedger.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AnalyticalAccounting.Entries;
using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AnalyticalAccounting.Reports;

/// <summary>
/// Reads the lines of the analytical ledger the reports are built on: the lines of the entries that were not reversed and are not
/// reversals themselves (Laravel "ContributionMarginReportService::base").
/// </summary>
/// <param name="entryLines">The lines of the entries.</param>
/// <param name="entries">The entries.</param>
/// <param name="executor">The query executor.</param>
public sealed class ReportLedger(IRepository<AnalyticalEntryLine> entryLines, IRepository<AnalyticalEntry> entries, IQueryExecutor executor)
{
    /// <summary>Reads the lines that match the filter.</summary>
    /// <param name="filter">The filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines.</returns>
    public Task<IReadOnlyList<LedgerRow>> RowsAsync(LedgerFilter filter, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filter);
        var pairs =
            from line in entryLines.Query()
            join entry in entries.Query() on line.AnalyticalEntryId equals entry.Id
            where !entry.IsReversed && entry.EntryType != AnalyticalEntryTypes.Reversal
            select new { Line = line, Entry = entry };
        if (filter.From is { } first)
        {
            pairs = pairs.Where(r => r.Line.PostingDate >= first);
        }

        if (filter.To is { } last)
        {
            pairs = pairs.Where(r => r.Line.PostingDate <= last);
        }

        if (filter.CostCenters is { } costCenters)
        {
            pairs = pairs.Where(r => costCenters.Contains(r.Line.CostCenterId));
        }

        if (filter.ProfitCenters is { } profitCenters)
        {
            pairs = pairs.Where(r => profitCenters.Contains(r.Line.ProfitCenterId));
        }

        if (filter.Project is { } project)
        {
            pairs = pairs.Where(r => r.Line.ProjectId == project);
        }

        if (filter.ProductLine is { } productLine)
        {
            pairs = pairs.Where(r => r.Line.ProductLineId == productLine);
        }

        if (filter.Elements is { } elements)
        {
            pairs = pairs.Where(r => elements.Contains(r.Line.CostElementType));
        }

        var rows = pairs.Select(r => new LedgerRow(r.Line.CostCenterId, r.Line.ProfitCenterId, r.Line.ProjectId, r.Line.ProductLineId, r.Line.CostElementType, r.Entry.EntryType, r.Line.Amount, r.Line.PostingDate));
        return executor.ToListAsync(rows, cancellationToken);
    }
}
