// <copyright file="LedgerCostReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.IndustrialCosting.Runs;

/// <summary>Reads the actual monthly costs of the ledger accounts that start with a prefix.</summary>
/// <param name="accounts">The accounts.</param>
/// <param name="entries">The journal entries.</param>
/// <param name="lines">The journal lines.</param>
public sealed class LedgerCostReader(IRepository<LedgerAccount> accounts, IRepository<JournalEntry> entries, IRepository<JournalLine> lines)
{
    /// <summary>Gets the net debit of the period.</summary>
    /// <param name="prefix">The account prefix.</param>
    /// <param name="year">The year.</param>
    /// <param name="month">The month.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cost, or <see langword="null"/> when the ledger has none, so that the manual pool applies.</returns>
    public Task<decimal?> NetDebitAsync(string prefix, int year, int month, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(prefix);
        return ReadAsync(prefix, year, month, cancellationToken);
    }

    private async Task<decimal?> ReadAsync(string prefix, int year, int month, CancellationToken cancellationToken)
    {
        var from = new DateOnly(year, month, 1);
        var to = from.AddMonths(1).AddDays(-1);
        var found = await accounts.ListAsync(a => a.AccountCode.StartsWith(prefix), cancellationToken).ConfigureAwait(false);
        var accountIds = found.Select(a => a.Id).ToList();
        var rows = await lines.ListAsync(l => accountIds.Contains(l.AccountId) && l.PostingDate >= from && l.PostingDate <= to, cancellationToken).ConfigureAwait(false);
        var entryIds = rows.Select(l => l.JournalEntryId).Distinct().ToList();
        var booked = (await entries
                .ListAsync(e => entryIds.Contains(e.Id) && (e.Status == JournalStatuses.Posted || e.Status == JournalStatuses.Reversed), cancellationToken)
                .ConfigureAwait(false))
            .Select(e => e.Id)
            .ToHashSet();
        var net = rows
            .Where(l => booked.Contains(l.JournalEntryId))
            .Sum(l => l.DebitAmount > 0m ? l.FunctionalDebit ?? l.DebitAmount : -(l.FunctionalCredit ?? l.CreditAmount));
        return net > 0m ? Math.Round(net, 4, MidpointRounding.AwayFromZero) : null;
    }
}
