// <copyright file="TaxF24LedgerPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxPayments;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>
/// Double entries of a delegation (Laravel "TaxLedgerPoster"): the transfer of the tax payables to "F24 payables" when it is compiled and the
/// bank settlement of that account when the quietanza is registered. Offset credits are taken from "Tax credits".
/// </summary>
/// <param name="journals">The journal poster.</param>
/// <param name="defaults">The default accounts.</param>
/// <param name="vatAccounts">The VAT settings.</param>
/// <param name="bankAccounts">The bank accounts.</param>
/// <param name="store">The delegations.</param>
public sealed class TaxF24LedgerPoster(
    LedgerSourcePoster journals,
    LedgerDefaultAccounts defaults,
    VatAccountResolver vatAccounts,
    IRepository<BankAccount> bankAccounts,
    TaxF24Store store)
{
    private const string Currency = "EUR";

    /// <summary>Posts the transfer of the payables of a compiled delegation.</summary>
    /// <param name="delegation">The delegation.</param>
    /// <param name="rows">The lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal entry.</returns>
    public Task<Guid> PostAccrualAsync(TaxF24Delegation delegation, IReadOnlyList<TaxF24Line> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(delegation);
        ArgumentNullException.ThrowIfNull(rows);
        return PostAccrualCoreAsync(delegation, rows, cancellationToken);
    }

    /// <summary>Posts the bank settlement of a delegation.</summary>
    /// <param name="delegation">The delegation.</param>
    /// <param name="paidOn">The payment date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal entry; <see langword="null"/> when nothing was paid by the bank.</returns>
    public Task<Guid?> PostPaymentAsync(TaxF24Delegation delegation, DateOnly paidOn, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(delegation);
        return PostPaymentCoreAsync(delegation, paidOn, cancellationToken);
    }

    private static JournalPostingLine Line(Guid account, decimal debit, decimal credit, string description) =>
        new() { AccountId = account, DebitAmount = debit, CreditAmount = credit, Currency = Currency, Description = description };

    private Task<Guid> PayableAsync(CancellationToken cancellationToken) =>
        defaults.LiabilityAsync("2259", "Debiti vs Erario per F24 (F24 Payables)", cancellationToken);

    private async Task<Guid> PostAccrualCoreAsync(TaxF24Delegation delegation, IReadOnlyList<TaxF24Line> rows, CancellationToken cancellationToken)
    {
        var catalog = await store.CatalogAsync(cancellationToken).ConfigureAwait(false);
        var debits = new Dictionary<Guid, decimal>();
        foreach (var line in rows.Where(l => l.DebitAmount > 0m))
        {
            var group = catalog.TryGetValue(line.TaxCode, out var entry) ? entry.TaxGroup : "other";
            var account = await DebitAccountAsync(group, line.TaxCode, cancellationToken).ConfigureAwait(false);
            debits[account] = debits.GetValueOrDefault(account) + line.DebitAmount;
        }

        var description = "F24 accrual " + delegation.Reference;
        List<JournalPostingLine> posting = [.. debits.Select(d => Line(d.Key, d.Value, 0m, description))];
        var offsets = rows.Sum(l => l.CreditAmount);
        var net = rows.Sum(l => l.DebitAmount) - offsets;
        if (net != 0m)
        {
            var payable = await PayableAsync(cancellationToken).ConfigureAwait(false);
            posting.Add(Line(payable, Math.Max(0m, -net), Math.Max(0m, net), description));
        }

        if (offsets > 0m)
        {
            var taxCredits = await defaults.ByCodeAsync("1480", "Crediti tributari (Tax Credits)", LedgerAccountTypes.Asset, NormalBalances.Debit, cancellationToken).ConfigureAwait(false);
            posting.Add(Line(taxCredits, 0m, offsets, description));
        }

        var posted = await journals.PostAsync(
            new SourcePosting("tax_f24_accrual", delegation.Id, delegation.PaymentDueDate, description, posting, delegation.Reference, "F24A-" + delegation.Reference),
            cancellationToken).ConfigureAwait(false);
        return posted.Entry.Id;
    }

    private async Task<Guid?> PostPaymentCoreAsync(TaxF24Delegation delegation, DateOnly paidOn, CancellationToken cancellationToken)
    {
        var net = delegation.FinalNetBalance;
        if (net <= 0m)
        {
            return null;
        }

        var account = delegation.BankAccountId is { } id ? await bankAccounts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var bank = account?.GlAccountId ?? await defaults.BankAsync(Currency, iban: null, cancellationToken).ConfigureAwait(false);
        var payable = await PayableAsync(cancellationToken).ConfigureAwait(false);
        var description = "F24 payment " + delegation.Reference;
        var posted = await journals.PostAsync(
            new SourcePosting("tax_f24_payment", delegation.Id, paidOn, description, [Line(payable, net, 0m, description), Line(bank, 0m, net, description)], delegation.Reference, "F24P-" + delegation.Reference),
            cancellationToken).ConfigureAwait(false);
        return posted.Entry.Id;
    }

    private async Task<Guid> DebitAccountAsync(string group, string taxCode, CancellationToken cancellationToken)
    {
        switch (group)
        {
            case "ravvedimento":
                return taxCode.StartsWith('8')
                    ? await defaults.ByCodeAsync("6980", "Sanzioni tributarie (Tax Penalties)", LedgerAccountTypes.Expense, NormalBalances.Debit, cancellationToken).ConfigureAwait(false)
                    : await defaults.ByCodeAsync("7040", "Interessi passivi tributari (Tax Interest)", LedgerAccountTypes.Expense, NormalBalances.Debit, cancellationToken).ConfigureAwait(false);
            case "iva":
                var settings = await vatAccounts.SettingsAsync(cancellationToken).ConfigureAwait(false);
                return settings.SettlementAccountId ?? await defaults.LiabilityAsync("2210", "Erario c/IVA (VAT Settlement)", cancellationToken).ConfigureAwait(false);
            case "ritenute":
                return await defaults.WithholdingPayableAsync(cancellationToken).ConfigureAwait(false);
            case "inps" or "inail":
                return await defaults.ContributionsPayableAsync(cancellationToken).ConfigureAwait(false);
            default:
                return await defaults.LiabilityAsync("2250", "Debiti tributari (Tax Payables)", cancellationToken).ConfigureAwait(false);
        }
    }
}
