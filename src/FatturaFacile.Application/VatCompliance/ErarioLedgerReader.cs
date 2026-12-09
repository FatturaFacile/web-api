// <copyright file="ErarioLedgerReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Accounting;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.VatCompliance;

/// <summary>
/// Reads the movements of the Erario c/IVA accounts (the VAT payable account of the chart: "Erario c/IVA", "IVA dovuta") from the
/// module journal.
/// </summary>
public static class ErarioLedgerReader
{
    /// <summary>
    /// Tells whether an account is an Erario c/IVA account.
    /// </summary>
    /// <param name="account">The account.</param>
    /// <returns>True for the VAT payable account.</returns>
    public static bool IsErarioAccount(LedgerAccount account)
    {
        ArgumentNullException.ThrowIfNull(account);

        return HasCode(account) || IsNamedAfterErario(account.Name);
    }

    /// <summary>
    /// Reads the postings of a year on the Erario c/IVA accounts: the posted entries of the module journal (the reversed ones
    /// included, their reversal cancels them) in the statutory ledger.
    /// </summary>
    /// <param name="accounts">The ledger account repository.</param>
    /// <param name="entries">The journal entry repository.</param>
    /// <param name="lines">The journal line repository.</param>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The movements.</returns>
    public static Task<ErarioLedger> ReadAsync(
        IRepository<LedgerAccount> accounts,
        IRepository<JournalEntry> entries,
        IRepository<JournalLine> lines,
        int year,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(accounts);
        ArgumentNullException.ThrowIfNull(entries);
        ArgumentNullException.ThrowIfNull(lines);

        return ReadCoreAsync(accounts, entries, lines, year, cancellationToken);
    }

    private static bool HasCode(LedgerAccount account) =>
        string.Equals(account.AccountCode, StandardAccount.OutputVat.Code, StringComparison.Ordinal);

    private static bool IsNamedAfterErario(string name) =>
        (name.Contains("erario", StringComparison.OrdinalIgnoreCase) && name.Contains("iva", StringComparison.OrdinalIgnoreCase))
        || name.Contains("iva dovuta", StringComparison.OrdinalIgnoreCase);

    private static async Task<ErarioLedger> ReadCoreAsync(
        IRepository<LedgerAccount> accounts,
        IRepository<JournalEntry> entries,
        IRepository<JournalLine> lines,
        int year,
        CancellationToken cancellationToken)
    {
        var erario = (await accounts.ListAsync(a => a.DeletedAt == null, cancellationToken).ConfigureAwait(false))
            .Where(IsErarioAccount)
            .Select(static a => a.Id)
            .ToList();
        if (erario.Count == 0)
        {
            return new ErarioLedger(AccountFound: false, []);
        }

        var first = new DateOnly(year, 1, 1);
        var last = new DateOnly(year, 12, 31);
        var posted = (await entries.ListAsync(
                e => e.DeletedAt == null && e.LedgerType == JournalTypes.StatutoryLedger && e.PostingDate >= first && e.PostingDate <= last,
                cancellationToken).ConfigureAwait(false))
            .Where(static e => e.IsPosted || string.Equals(e.Status, JournalStatuses.Reversed, StringComparison.Ordinal))
            .ToDictionary(static e => e.Id);
        var ids = posted.Keys.ToList();
        var movements = await lines.ListAsync(l => erario.Contains(l.AccountId) && ids.Contains(l.JournalEntryId), cancellationToken).ConfigureAwait(false);

        return new ErarioLedger(
            AccountFound: true,
            [.. movements.Select(l => (posted[l.JournalEntryId].PostingDate.ToDateTime(TimeOnly.MinValue), l.LedgerCredit() - l.LedgerDebit()))]);
    }
}
