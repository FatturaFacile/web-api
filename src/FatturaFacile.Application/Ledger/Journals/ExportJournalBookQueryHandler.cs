// <copyright file="ExportJournalBookQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.Ledger.FiscalYears;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Handles <see cref="ExportJournalBookQuery"/>.
/// </summary>
/// <param name="years">The fiscal year repository.</param>
/// <param name="entries">The journal repository.</param>
/// <param name="lines">The journal line repository.</param>
/// <param name="accounts">The account repository.</param>
/// <param name="currency">The accounting currency.</param>
public sealed class ExportJournalBookQueryHandler(
    IRepository<FiscalYear> years,
    IRepository<JournalEntry> entries,
    IRepository<JournalLine> lines,
    IRepository<LedgerAccount> accounts,
    AccountingCurrency currency) : IRequestHandler<ExportJournalBookQuery, LedgerExportFile>
{
    /// <inheritdoc/>
    public Task<LedgerExportFile> Handle(ExportJournalBookQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool InRange(JournalEntry entry, DateOnly? from, DateOnly? to) =>
        (from is null || entry.PostingDate >= from) && (to is null || entry.PostingDate <= to);

    private async Task<LedgerExportFile> HandleCoreAsync(ExportJournalBookQuery query, CancellationToken cancellationToken)
    {
        var year = await years.GetByIdAsync(query.FiscalYearId!.Value, cancellationToken).ConfigureAwait(false) ?? throw FiscalCalendarErrors.YearMissing();
        var yearId = year.Id;
        var from = query.From;
        var to = query.To;
        var found = (await entries.ListAsync(e => e.FiscalYearId == yearId && e.JournalNumber != null, cancellationToken).ConfigureAwait(false))
            .Where(e => JournalStatuses.IsLedgerStatus(e.Status) && InRange(e, from, to))
            .OrderBy(e => e.PostingDate)
            .ThenBy(e => e.JournalNumber)
            .ToList();
        IReadOnlyCollection<Guid> entryIds = [.. found.Select(e => e.Id)];
        var rows = entryIds.Count == 0 ? [] : await lines.ListAsync(l => entryIds.Contains(l.JournalEntryId), cancellationToken).ConfigureAwait(false);
        var accountIds = rows.Select(l => l.AccountId).Distinct().ToList();
        var known = accountIds.Count == 0
            ? []
            : (await accounts.ListAsync(a => accountIds.Contains(a.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(a => a.Id);
        var code = await currency.CodeAsync(cancellationToken).ConfigureAwait(false);
        return JournalBookWriter.Write(year, found, rows.ToLookup(l => l.JournalEntryId), known, code);
    }
}
