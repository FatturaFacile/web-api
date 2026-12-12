// <copyright file="F24SettlementPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Application.Ledger.Withholding;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>
/// Closes the ledger when the quietanza confirms the payment (Laravel "F24SettlementPoster"): the VAT and withholding settlements the form
/// pays are marked paid by their own services, every other debit line is posted on the liability account of its tax family against the
/// bank, and the compensated credits leave the tax credit account.
/// </summary>
/// <param name="bankAccounts">The bank accounts.</param>
/// <param name="ledgerAccounts">The ledger accounts of the treasury.</param>
/// <param name="journals">The source postings.</param>
/// <param name="vatSettlements">The VAT settlements.</param>
/// <param name="vatPosting">The VAT payment.</param>
/// <param name="withholdingSettlements">The withholding settlements.</param>
/// <param name="withholdingPayment">The withholding payment.</param>
public sealed class F24SettlementPoster(
    IRepository<BankAccount> bankAccounts,
    TreasuryLedgerAccounts ledgerAccounts,
    LedgerSourcePoster journals,
    IRepository<VatSettlement> vatSettlements,
    VatSettlementPostingService vatPosting,
    IRepository<WithholdingSettlement> withholdingSettlements,
    WithholdingSettlementPaymentService withholdingPayment)
{
    /// <summary>The source type of the entry of the debit lines.</summary>
    public const string SettlementSource = "f24_delegation";

    /// <summary>The source type of the entry of the compensated credits.</summary>
    public const string CompensationSource = "f24_delegation_compensation";

    private const string Currency = "EUR";

    /// <summary>Posts the payment of a delegation on the day of its quietanza.</summary>
    /// <param name="delegation">The delegation, with its quietanza data.</param>
    /// <param name="rows">Its lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The posted entries.</returns>
    public Task<F24SettlementJournals> SettleAsync(F24Delegation delegation, IReadOnlyList<F24DelegationLine> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(delegation);
        ArgumentNullException.ThrowIfNull(rows);
        return SettleCoreAsync(delegation, rows, cancellationToken);
    }

    private static JournalPostingLine Line(Guid account, decimal debit, decimal credit, string description) =>
        new() { AccountId = account, DebitAmount = debit, CreditAmount = credit, Currency = Currency, Description = description };

    private async Task<F24SettlementJournals> SettleCoreAsync(F24Delegation delegation, IReadOnlyList<F24DelegationLine> rows, CancellationToken cancellationToken)
    {
        var account = (delegation.BankAccountId is { } id ? await bankAccounts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null)
            ?? throw F24Errors.BankAccountRequired();
        var bank = TreasuryLedgerAccounts.BankOf(account, "bank_account_id");
        var date = delegation.QuietanzaDate!.Value;
        var postable = new List<F24DelegationLine>();
        foreach (var line in rows.Where(l => l.DebitAmount > 0m))
        {
            if (!await PaySourceAsync(line, date, bank, cancellationToken).ConfigureAwait(false))
            {
                postable.Add(line);
            }
        }

        var settlement = await PostDebitsAsync(delegation, postable, bank, cancellationToken).ConfigureAwait(false);
        var compensation = await PostCompensationAsync(delegation, rows.Sum(l => l.CreditAmount), bank, cancellationToken).ConfigureAwait(false);
        return new F24SettlementJournals(settlement, compensation);
    }

    private async Task<bool> PaySourceAsync(F24DelegationLine line, DateOnly date, Guid bank, CancellationToken cancellationToken)
    {
        if (!string.Equals(line.LineKind, F24LineKinds.Tax, StringComparison.Ordinal) || line.SourceId is not { } sourceId)
        {
            return false;
        }

        if (string.Equals(line.SourceType, F24LineSources.VatSettlement, StringComparison.Ordinal)
            && await vatSettlements.GetByIdAsync(sourceId, cancellationToken).ConfigureAwait(false) is { } vat)
        {
            // A settlement already paid by hand is not paid twice.
            if (!string.Equals(vat.Status, VatSettlementStatuses.Paid, StringComparison.Ordinal))
            {
                await vatPosting.PayAsync(vat, date, bank, cancellationToken).ConfigureAwait(false);
                vatSettlements.Update(vat);
            }

            return true;
        }

        if (string.Equals(line.SourceType, F24LineSources.WithholdingSettlement, StringComparison.Ordinal)
            && await withholdingSettlements.GetByIdAsync(sourceId, cancellationToken).ConfigureAwait(false) is { } withholding)
        {
            if (!string.Equals(withholding.Status, WithholdingSettlementStatuses.Paid, StringComparison.Ordinal))
            {
                await withholdingPayment.PayAsync(withholding, date, bank, cancellationToken).ConfigureAwait(false);
                withholdingSettlements.Update(withholding);
            }

            return true;
        }

        return false;
    }

    private async Task<Guid?> PostDebitsAsync(F24Delegation delegation, List<F24DelegationLine> rows, Guid bank, CancellationToken cancellationToken)
    {
        if (rows.Count == 0)
        {
            return null;
        }

        var totals = new Dictionary<Guid, decimal>();
        foreach (var line in rows)
        {
            var account = await ledgerAccounts.ConfiguredAsync(F24AccountFamilies.SettingOf(line), "lines", cancellationToken).ConfigureAwait(false);
            totals[account] = totals.GetValueOrDefault(account) + line.DebitAmount;
        }

        var description = string.Create(CultureInfo.InvariantCulture, $"F24 payment {delegation.QuietanzaDate:yyyy-MM-dd}, quietanza {delegation.QuietanzaProtocol}");
        List<JournalPostingLine> entry = [.. totals.Select(t => Line(t.Key, t.Value, 0m, description))];
        entry.Add(Line(bank, 0m, totals.Values.Sum(), description));
        return await PostAsync(delegation, SettlementSource, description, entry, cancellationToken).ConfigureAwait(false);
    }

    private async Task<Guid?> PostCompensationAsync(F24Delegation delegation, decimal credits, Guid bank, CancellationToken cancellationToken)
    {
        if (credits <= 0m)
        {
            return null;
        }

        var account = await ledgerAccounts.ConfiguredAsync("f24_tax_credit_account_code", "lines", cancellationToken).ConfigureAwait(false);
        var description = string.Create(CultureInfo.InvariantCulture, $"F24 credits compensated {delegation.QuietanzaDate:yyyy-MM-dd}, quietanza {delegation.QuietanzaProtocol}");
        List<JournalPostingLine> entry = [Line(bank, credits, 0m, description), Line(account, 0m, credits, description)];
        return await PostAsync(delegation, CompensationSource, description, entry, cancellationToken).ConfigureAwait(false);
    }

    private async Task<Guid?> PostAsync(F24Delegation delegation, string source, string description, List<JournalPostingLine> lines, CancellationToken cancellationToken)
    {
        var posted = await journals.PostAsync(
            new SourcePosting(source, delegation.Id, delegation.QuietanzaDate!.Value, description, lines, "F24 " + delegation.QuietanzaProtocol, SourcePosting.NewEntryNumber("TRS")),
            cancellationToken).ConfigureAwait(false);
        return posted.Entry.Id;
    }
}
