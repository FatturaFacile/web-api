// <copyright file="CurrencyPositionReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.FxRevaluations;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Currencies.Positions;

/// <summary>
/// Reads the positions in a foreign currency of the company at a day (Laravel "CurrencyPositionProvider"), the base of the exposure and
/// of the revaluation: the open receivables and payables per currency and control account with their book value at the historical rate,
/// and the active bank accounts and cash registers linked to a ledger account, with their balance in the currency and their book value.
/// </summary>
/// <param name="openItems">The open item reader.</param>
/// <param name="ledgerAccounts">The ledger accounts.</param>
/// <param name="bankAccounts">The bank accounts.</param>
/// <param name="cashRegisters">The cash registers.</param>
/// <param name="entries">The journal entries.</param>
/// <param name="journalLines">The journal lines.</param>
public sealed class CurrencyPositionReader(
    FxOpenItemReader openItems,
    IRepository<LedgerAccount> ledgerAccounts,
    IRepository<BankAccount> bankAccounts,
    IRepository<CashRegister> cashRegisters,
    IRepository<JournalEntry> entries,
    IRepository<JournalLine> journalLines)
{
    /// <summary>Reads the positions; a position with a zero balance and a zero book value is left out.</summary>
    /// <param name="functionalCurrency">The currency of the books; its items are not positions.</param>
    /// <param name="asOf">The day.</param>
    /// <param name="currencies">The only currencies to read, or <see langword="null"/> for every one.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The positions: receivables, payables, banks, then cash registers.</returns>
    public Task<IReadOnlyList<CurrencyPosition>> ReadAsync(string functionalCurrency, DateOnly asOf, IReadOnlyList<string>? currencies, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(functionalCurrency);
        return ReadCoreAsync(functionalCurrency, asOf, currencies, cancellationToken);
    }

    private static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    private static decimal FunctionalValue(JournalLine line, string functionalCurrency)
    {
        if (line.FunctionalDebit is not null || line.FunctionalCredit is not null)
        {
            return (line.FunctionalDebit ?? 0m) - (line.FunctionalCredit ?? 0m);
        }

        var isDebit = line.DebitAmount > 0m;
        var booked = isDebit ? line.DebitAmount : line.CreditAmount;
        var amount = string.Equals(line.Currency, functionalCurrency, StringComparison.Ordinal) ? booked : line.AmountInFunctionalCurrency;
        return isDebit ? amount : -amount;
    }

    private async Task<IReadOnlyList<CurrencyPosition>> ReadCoreAsync(string functional, DateOnly asOf, IReadOnlyList<string>? currencies, CancellationToken cancellationToken)
    {
        var only = currencies?.Select(c => c.ToUpperInvariant()).ToHashSet(StringComparer.Ordinal);
        var positions = new List<CurrencyPosition>();
        positions.AddRange(await OpenItemPositionsAsync(functional, asOf, only, cancellationToken).ConfigureAwait(false));
        positions.AddRange(await AccountPositionsAsync(functional, asOf, only, cancellationToken).ConfigureAwait(false));
        return [.. positions.Where(p => p.CurrencyBalance != 0m || p.BookValue != 0m)];
    }

    private async Task<List<CurrencyPosition>> OpenItemPositionsAsync(string functional, DateOnly asOf, HashSet<string>? only, CancellationToken cancellationToken)
    {
        var groups = (await openItems.ReadGroupsAsync(functional, asOf, currency: null, cancellationToken).ConfigureAwait(false))
            .Where(g => only?.Contains(g.Currency) != false)
            .ToList();
        var ids = groups.Select(g => g.AccountId).Distinct().ToList();
        var codes = (await ledgerAccounts.ListAsync(a => ids.Contains(a.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(a => a.Id, a => a.AccountCode);
        return
        [
            .. groups.Select(g =>
            {
                var sign = string.Equals(g.Side, FxRevaluationSides.Payable, StringComparison.Ordinal) ? -1m : 1m;
                var lineType = string.Equals(g.Side, FxRevaluationSides.Payable, StringComparison.Ordinal) ? CurrencyRevaluationLineTypes.Payable : CurrencyRevaluationLineTypes.Receivable;
                return new CurrencyPosition(lineType, g.Currency, codes.GetValueOrDefault(g.AccountId), g.AccountId, g.Open * sign, Round(g.Book) * sign);
            }),
        ];
    }

    private async Task<List<CurrencyPosition>> AccountPositionsAsync(string functional, DateOnly asOf, HashSet<string>? only, CancellationToken cancellationToken)
    {
        var positions = new List<CurrencyPosition>();
        var banks = await bankAccounts.ListAsync(a => a.IsActive && a.Currency != functional && a.GlAccountId != null, cancellationToken).ConfigureAwait(false);
        foreach (var bank in banks.Where(b => only?.Contains(b.Currency) != false).OrderBy(b => b.Iban, StringComparer.Ordinal))
        {
            positions.Add(await AccountPositionAsync(CurrencyRevaluationLineTypes.Bank, bank.Currency, bank.GlAccountId!.Value, bank.Iban, functional, asOf, cancellationToken).ConfigureAwait(false));
        }

        var registers = await cashRegisters.ListAsync(r => r.IsActive && r.Currency != functional, cancellationToken).ConfigureAwait(false);
        foreach (var register in registers.Where(r => only?.Contains(r.Currency) != false).OrderBy(r => r.Code, StringComparer.Ordinal))
        {
            positions.Add(await AccountPositionAsync(CurrencyRevaluationLineTypes.Cash, register.Currency, register.GlAccountId, register.Code, functional, asOf, cancellationToken).ConfigureAwait(false));
        }

        return positions;
    }

    private async Task<CurrencyPosition> AccountPositionAsync(string lineType, string currency, Guid accountId, string reference, string functional, DateOnly asOf, CancellationToken cancellationToken)
    {
        var lines = await journalLines.ListAsync(l => l.AccountId == accountId && l.PostingDate <= asOf, cancellationToken).ConfigureAwait(false);
        var entryIds = lines.Select(l => l.JournalEntryId).Distinct().ToList();
        var booked = (await entries.ListAsync(e => entryIds.Contains(e.Id) && (e.Status == JournalStatuses.Posted || e.Status == JournalStatuses.Reversed), cancellationToken).ConfigureAwait(false))
            .Select(e => e.Id)
            .ToHashSet();
        var foreign = 0m;
        var book = 0m;
        foreach (var line in lines.Where(l => booked.Contains(l.JournalEntryId)))
        {
            if (string.Equals(line.Currency, currency, StringComparison.Ordinal))
            {
                foreign += line.DebitAmount - line.CreditAmount;
            }

            book += FunctionalValue(line, functional);
        }

        return new CurrencyPosition(lineType, currency, reference, accountId, Round(foreign), Round(book));
    }
}
