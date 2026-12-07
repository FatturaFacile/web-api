// <copyright file="ExportFecQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Ledger.Statements;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Fec;

/// <summary>
/// Handles <see cref="ExportFecQuery"/>: the posted and reversed entries of the statutory book of the year, in order of posting date
/// and journal number. The user needs accounting access; the SIREN of the file name comes from the tenant.
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="calendar">The fiscal calendar lookups.</param>
/// <param name="entries">The journal repository.</param>
/// <param name="lines">The journal line repository.</param>
/// <param name="accounts">The account repository.</param>
/// <param name="tenants">The tenant repository.</param>
/// <param name="tenantProvider">The tenant provider.</param>
/// <param name="currency">The accounting currency.</param>
public sealed class ExportFecQueryHandler(
    LedgerAccountingAccess access,
    StatementCalendar calendar,
    IRepository<JournalEntry> entries,
    IRepository<JournalLine> lines,
    IRepository<LedgerAccount> accounts,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    AccountingCurrency currency) : IRequestHandler<ExportFecQuery, LedgerExportFile>
{
    /// <inheritdoc/>
    public Task<LedgerExportFile> Handle(ExportFecQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LedgerExportFile> HandleCoreAsync(ExportFecQuery query, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var year = await calendar.YearAsync(query.FiscalYearId!.Value, cancellationToken).ConfigureAwait(false);
        var yearId = year.Id;
        var found = (await entries.ListAsync(e => e.FiscalYearId == yearId && e.LedgerType == JournalTypes.StatutoryLedger, cancellationToken).ConfigureAwait(false))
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
        var tenant = tenantProvider.TenantId is { } tenantId ? await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false) : null;
        var code = await currency.CodeAsync(cancellationToken).ConfigureAwait(false);
        return FecWriter.Write(year, FecWriter.Siren(tenant?.FiscalCode, tenant?.VatNumber), found, rows.ToLookup(l => l.JournalEntryId), known, code);
    }
}
