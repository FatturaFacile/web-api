// <copyright file="LedgerEntryWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Accounting;

/// <summary>
/// The writer of the automatic postings of the desktop workflows (supplier invoices, payments, depreciation, VAT returns): it
/// resolves their accounts in the module chart and books the entries through the unified module journal
/// (<see cref="LedgerSourcePoster"/>), so the fiscal period checks, the currency conversion and the one-entry-per-source rule apply
/// to them as to every other module. It replaces the legacy journal writer that stored its own ledger rows.
/// </summary>
/// <param name="poster">The module journal poster.</param>
/// <param name="postingAccounts">The posting accounts chosen by the tenant.</param>
/// <param name="accounts">The ledger account repository.</param>
/// <param name="calendar">The desktop fiscal calendar, which opens the fiscal year of a posting date when it is not open yet.</param>
public sealed class LedgerEntryWriter(
    LedgerSourcePoster poster,
    LedgerPostingAccounts postingAccounts,
    IRepository<LedgerAccount> accounts,
    DesktopFiscalCalendar calendar)
{
    /// <summary>
    /// Returns the account of a standard account: the one the tenant chose for the posting role when there is one, otherwise the
    /// account with the standard code, created in the chart when missing.
    /// </summary>
    /// <param name="account">The standard account.</param>
    /// <param name="role">The posting role (one of <see cref="PostingAccountRoles"/>) the tenant may have configured, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The module ledger account identifier.</returns>
    public Task<Guid> AccountAsync(StandardAccount account, string? role, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(account);
        return AccountCoreAsync(account, role, cancellationToken);
    }

    /// <summary>
    /// Books the entry of a source document through the module journal (the caller saves the entry; the fiscal year of the date is
    /// opened and saved when it does not exist yet). A source document books once: repeating the call returns the entry that exists.
    /// </summary>
    /// <param name="request">The posting.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The booked entry with its lines.</returns>
    /// <exception cref="Exceptions.RequestValidationException">The period is missing, closed or locked, or the entry is refused.</exception>
    public Task<PostedJournal> PostAsync(LedgerEntryRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return PostCoreAsync(request, cancellationToken);
    }

    private static string EntryPrefix(string sourceType) => sourceType switch
    {
        JournalTypes.VendorInvoiceSource => "AC",
        JournalTypes.FixedAssetDepreciationSource => "AMM",
        JournalTypes.VatReturnSource => "IVA",
        JournalTypes.CustomerPaymentSource => "INC",
        JournalTypes.SupplierPaymentSource => "PAG",
        _ => "JE",
    };

    private async Task<PostedJournal> PostCoreAsync(LedgerEntryRequest request, CancellationToken cancellationToken)
    {
        var date = DateOnly.FromDateTime(request.Date);
        await calendar.EnsureOpenAsync(date, cancellationToken).ConfigureAwait(false);

        var lines = request.Lines
            .Where(static l => l.Debit != 0m || l.Credit != 0m)
            .Select(l => new JournalPostingLine
            {
                AccountId = l.AccountId,
                DebitAmount = l.Debit,
                CreditAmount = l.Credit,
                Currency = request.Currency,
                Description = request.Description,
            })
            .ToList();

        return await poster.PostAsync(
            new SourcePosting(
                request.SourceType,
                request.SourceId,
                date,
                request.Description,
                lines,
                request.DocumentNumber,
                SourcePosting.NewEntryNumber(EntryPrefix(request.SourceType))),
            cancellationToken).ConfigureAwait(false);
    }

    private async Task<Guid> AccountCoreAsync(StandardAccount account, string? role, CancellationToken cancellationToken)
    {
        if (role is not null && await postingAccounts.FindAsync(role, cancellationToken).ConfigureAwait(false) is { } chosen)
        {
            return chosen.Id;
        }

        var code = account.Code;
        var existing = (await accounts.ListAsync(a => a.AccountCode == code, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (existing is not null)
        {
            return existing.Id;
        }

        LedgerAccount created = new(account.Code, account.Name, account.AccountType, account.NormalBalance);
        await accounts.AddAsync(created, cancellationToken).ConfigureAwait(false);
        return created.Id;
    }
}
