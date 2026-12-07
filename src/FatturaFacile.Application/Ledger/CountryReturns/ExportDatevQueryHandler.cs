// <copyright file="ExportDatevQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.CountryReturns;

/// <summary>
/// Handles <see cref="ExportDatevQuery"/>: the posted and reversed entries of the statutory book posted between the two days, in
/// order of posting date, journal number and entry number. The user needs accounting access.
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="entries">The journal repository.</param>
/// <param name="lines">The journal line repository.</param>
/// <param name="accounts">The account repository.</param>
/// <param name="currency">The accounting currency.</param>
/// <param name="clock">The clock, for the creation instant of the file.</param>
public sealed class ExportDatevQueryHandler(
    LedgerAccountingAccess access,
    IRepository<JournalEntry> entries,
    IRepository<JournalLine> lines,
    IRepository<LedgerAccount> accounts,
    AccountingCurrency currency,
    IDateTimeProvider clock) : IRequestHandler<ExportDatevQuery, LedgerExportFile>
{
    /// <inheritdoc/>
    public Task<LedgerExportFile> Handle(ExportDatevQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LedgerExportFile> HandleCoreAsync(ExportDatevQuery query, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var first = query.From.GetValueOrDefault();
        var last = query.To.GetValueOrDefault();
        var found = (await entries.ListAsync(e => e.LedgerType == JournalTypes.StatutoryLedger && e.PostingDate >= first && e.PostingDate <= last, cancellationToken).ConfigureAwait(false))
            .Where(e => JournalStatuses.IsLedgerStatus(e.Status))
            .OrderBy(e => e.PostingDate)
            .ThenBy(e => e.JournalNumber)
            .ThenBy(e => e.EntryNumber, StringComparer.Ordinal)
            .ToList();
        IReadOnlyCollection<Guid> entryIds = [.. found.Select(e => e.Id)];
        var rows = entryIds.Count == 0 ? [] : await lines.ListAsync(l => entryIds.Contains(l.JournalEntryId), cancellationToken).ConfigureAwait(false);
        var accountIds = rows.Select(l => l.AccountId).Distinct().ToList();
        var known = accountIds.Count == 0
            ? []
            : (await accounts.ListAsync(a => accountIds.Contains(a.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(a => a.Id);
        var header = new DatevHeader(
            query.ConsultantNumber ?? DatevWriter.DefaultConsultantNumber,
            query.ClientNumber ?? DatevWriter.DefaultClientNumber,
            query.AccountLength ?? DatevWriter.DefaultAccountLength,
            first,
            last,
            clock.UtcNow,
            await currency.CodeAsync(cancellationToken).ConfigureAwait(false));
        return DatevWriter.Write(header, found, rows.ToLookup(l => l.JournalEntryId), known);
    }
}
