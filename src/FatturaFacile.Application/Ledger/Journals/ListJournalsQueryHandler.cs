// <copyright file="ListJournalsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Handles <see cref="ListJournalsQuery"/>.
/// </summary>
/// <param name="entries">The journal repository.</param>
/// <param name="lines">The journal line repository.</param>
/// <param name="periods">The fiscal period repository.</param>
/// <param name="gridQuery">The grid pipeline.</param>
public sealed class ListJournalsQueryHandler(
    IRepository<JournalEntry> entries,
    IRepository<JournalLine> lines,
    IRepository<FiscalPeriod> periods,
    IGridQuery gridQuery) : IRequestHandler<ListJournalsQuery, GridResult<JournalDto>>
{
    /// <summary>
    /// Gets the columns the grid can filter, sort and group by.
    /// </summary>
    public static GridColumnMap<JournalEntry> Columns { get; } = new GridColumnMap<JournalEntry>()
        .Add("id", e => e.Id)
        .Add("entry_number", e => e.EntryNumber)
        .Add("journal_number", e => e.JournalNumber)
        .Add("fiscal_period_id", e => e.FiscalPeriodId)
        .Add("fiscal_year_id", e => e.FiscalYearId)
        .Add("posting_date", e => e.PostingDate)
        .Add("document_date", e => e.DocumentDate)
        .Add("ledger_type", e => e.LedgerType)
        .Add("journal_type", e => e.JournalType)
        .Add("description", e => e.Description)
        .Add("source_document_type", e => e.SourceDocumentType)
        .Add("status", e => e.Status)
        .Add("total_amount", e => e.TotalAmount)
        .Add("posted_at", e => e.PostedAt)
        .Add("recurring_journal_id", e => e.RecurringJournalId)
        .Add("fiduciary_verified", e => e.FiduciaryVerified)
        .Add("created_at", e => e.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<JournalDto>> Handle(ListJournalsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<JournalDto>> HandleCoreAsync(ListJournalsQuery request, CancellationToken cancellationToken)
    {
        var query = entries.Query();
        if (!string.IsNullOrEmpty(request.Status))
        {
            var status = request.Status;
            query = query.Where(e => e.Status == status);
        }

        if (request.FiscalPeriodId is { } periodId)
        {
            query = query.Where(e => e.FiscalPeriodId == periodId);
        }

        if (request.FiscalYearId is { } yearId)
        {
            var periodIds = (await periods.ListAsync(p => p.FiscalYearId == yearId, cancellationToken).ConfigureAwait(false)).Select(p => p.Id).ToList();
            query = query.Where(e => periodIds.Contains(e.FiscalPeriodId));
        }

        if (request.FiduciaryVerified is { } verified)
        {
            query = query.Where(e => e.FiduciaryVerified == verified);
        }

        var page = await gridQuery.ExecuteAsync(query.OrderByDescending(e => e.PostingDate), Columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        IReadOnlyCollection<Guid> ids = [.. (page.Page?.Items ?? []).Select(e => e.Id)];
        var loaded = ids.Count == 0 ? [] : await lines.ListAsync(l => ids.Contains(l.JournalEntryId), cancellationToken).ConfigureAwait(false);
        var byEntry = loaded.ToLookup(l => l.JournalEntryId);
        return page.Map(e => JournalDto.From(e, [.. byEntry[e.Id]], openNotesCount: 0));
    }
}
