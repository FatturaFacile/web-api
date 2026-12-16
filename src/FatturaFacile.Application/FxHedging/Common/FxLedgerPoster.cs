// <copyright file="FxLedgerPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.FxHedging.Common;

/// <summary>
/// Posts the entries of the module to the general ledger (Laravel "HedgingLedgerPoster"). The ledger account of every role comes from the mapping of
/// the company; a missing mapping refuses the posting (422) and names the roles, nothing is booked to an invented account. The entry is booked once:
/// a posted entry is returned as it is.
/// </summary>
/// <param name="mappings">The account mappings.</param>
/// <param name="poster">The journal poster.</param>
/// <param name="profile">The profile of the active company.</param>
/// <param name="clock">The clock.</param>
public sealed class FxLedgerPoster(IRepository<FxAccountMapping> mappings, LedgerSourcePoster poster, FxTenantProfile profile, IDateTimeProvider clock)
{
    /// <summary>The source type of the journal entries the module books.</summary>
    public const string SourceType = "fx_hedging_entry";

    /// <summary>Posts a proposed entry; the caller saves the unit of work.</summary>
    /// <param name="entry">The entry.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry, posted.</returns>
    /// <exception cref="BusinessRuleViolationException">A role has no ledger account, or the entry is not balanced.</exception>
    public Task<FxAccountingEntry> PostAsync(FxAccountingEntry entry, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entry);
        return PostCoreAsync(entry, cancellationToken);
    }

    private async Task<FxAccountingEntry> PostCoreAsync(FxAccountingEntry entry, CancellationToken cancellationToken)
    {
        if (string.Equals(entry.Status, FxEntryStatuses.Posted, StringComparison.Ordinal))
        {
            return entry;
        }

        var rows = FxEntryLines.Parse(entry.Lines);
        var roles = rows.Select(l => l.Role).Distinct(StringComparer.Ordinal).ToList();
        var mapped = await mappings.ListAsync(m => roles.Contains(m.Role), cancellationToken).ConfigureAwait(false);
        var accounts = mapped.GroupBy(m => m.Role, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.First().AccountId, StringComparer.Ordinal);
        var missing = roles.Where(r => !accounts.ContainsKey(r)).ToList();
        if (missing.Count > 0)
        {
            throw FxHedgingErrors.AccountMappingMissing(string.Join(", ", missing));
        }

        var debit = FxFormat.Money(rows.Sum(l => l.Debit));
        var credit = FxFormat.Money(rows.Sum(l => l.Credit));
        if (debit != credit)
        {
            throw FxHedgingErrors.EntryNotBalanced(debit.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture), credit.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture));
        }

        var facts = await profile.LoadAsync(cancellationToken).ConfigureAwait(false);
        var lines = rows.Select(l => new JournalPostingLine
        {
            AccountId = accounts[l.Role],
            DebitAmount = l.Debit,
            CreditAmount = l.Credit,
            Description = l.Description,
            Currency = facts.ReportingCurrency,
        }).ToList();
        var posted = await poster.PostAsync(
            new SourcePosting(SourceType, entry.Id, entry.EntryDate, entry.Description, lines, EntryNumber: SourcePosting.NewEntryNumber("FXH"), JournalType: JournalTypes.Adjusting),
            cancellationToken).ConfigureAwait(false);
        entry.Status = FxEntryStatuses.Posted;
        entry.JournalEntryId = posted.Entry.Id;
        entry.PostedAt = clock.UtcNow;
        return entry;
    }
}
