// <copyright file="VatSettlementPostingService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// Books a VAT settlement and its payment in the ledger (Laravel "VatSettlementService::post" and "markPaid"). The settlement entry
/// clears the output and input VAT accounts of the period against the settlement account, dated the last day of the period; the
/// settlement entry also books the quarterly interest, and the payment entry debits the settlement account against the bank account. The caller runs this in a
/// transaction and saves the changes. The entries go through the real <see cref="JournalPostingService"/>.
/// </summary>
/// <param name="settings">The VAT settings repository.</param>
/// <param name="accounts">The account repository.</param>
/// <param name="reader">The VAT ledger reader.</param>
/// <param name="posting">The journal posting service.</param>
/// <param name="periods">The fiscal period resolver.</param>
/// <param name="actor">The acting user.</param>
/// <param name="unitOfWork">The unit of work, used to save an interest account created on first use.</param>
public sealed class VatSettlementPostingService(
    IRepository<VatTaxSetting> settings,
    IRepository<LedgerAccount> accounts,
    VatLedgerReader reader,
    JournalPostingService posting,
    FiscalPeriodResolver periods,
    ClosingActor actor,
    IUnitOfWork unitOfWork)
{
    private const string DefaultInterestAccountCode = "7500";
    private const string DefaultInterestAccountName = "Interessi su IVA trimestrale (Quarterly VAT Interest)";

    /// <summary>
    /// Posts the settlement entry of a calculated settlement.
    /// </summary>
    /// <param name="settlement">The settlement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry with its lines.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ConflictException">The settlement is not calculated.</exception>
    /// <exception cref="FatturaFacile.Application.Exceptions.RequestValidationException">The accounts or the period are not ready, or there is no VAT to settle.</exception>
    public Task<PostedJournal> PostAsync(VatSettlement settlement, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(settlement);
        return PostCoreAsync(settlement, cancellationToken);
    }

    /// <summary>
    /// Pays a posted settlement: the payment entry is posted when a bank account is given and there is something to pay.
    /// </summary>
    /// <param name="settlement">The settlement.</param>
    /// <param name="paymentDate">The day of the payment.</param>
    /// <param name="bankAccountId">The bank account of the ledger the payment leaves, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the settlement is marked as paid.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ConflictException">The settlement is not posted.</exception>
    /// <exception cref="FatturaFacile.Application.Exceptions.RequestValidationException">The bank account, the settlement account or the period is not valid.</exception>
    public Task PayAsync(VatSettlement settlement, DateOnly paymentDate, Guid? bankAccountId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(settlement);
        return PayCoreAsync(settlement, paymentDate, bankAccountId, cancellationToken);
    }

    private static JournalPostingLine Debit(Guid account, decimal amount, string currency, string description) =>
        new() { AccountId = account, DebitAmount = amount, Currency = currency, Description = description };

    private static JournalPostingLine Credit(Guid account, decimal amount, string currency, string description) =>
        new() { AccountId = account, CreditAmount = amount, Currency = currency, Description = description };

    private static void AddClearing(List<JournalPostingLine> lines, Guid account, decimal debit, string currency, string description)
    {
        if (debit > 0m)
        {
            lines.Add(Debit(account, debit, currency, description));
        }
        else if (debit < 0m)
        {
            lines.Add(Credit(account, -debit, currency, description));
        }
    }

    private async Task<PostedJournal> PostCoreAsync(VatSettlement settlement, CancellationToken cancellationToken)
    {
        if (!string.Equals(settlement.Status, VatSettlementStatuses.Calculated, StringComparison.Ordinal))
        {
            throw TaxSettlementErrors.NotCalculatedYet(settlement.Status);
        }

        var values = await ValuesAsync(cancellationToken).ConfigureAwait(false);
        var settlementAccount = await SettlementAccountAsync(values, cancellationToken).ConfigureAwait(false);
        var label = $"VAT settlement {settlement.SettlementPeriod}";
        var outputs = await reader.RowsAsync(VatSettlementCalculationService.AccountIds(values.OutputVatAccountIds), settlement.PeriodFrom, settlement.PeriodTo, cancellationToken).ConfigureAwait(false);
        var inputs = await reader.RowsAsync(VatSettlementCalculationService.AccountIds(values.InputVatAccountIds), settlement.PeriodFrom, settlement.PeriodTo, cancellationToken).ConfigureAwait(false);
        List<JournalPostingLine> lines = [];
        var outputTotal = 0m;
        foreach (var account in outputs.GroupBy(r => (r.AccountId, r.AccountCode)))
        {
            var net = account.Sum(r => r.OutputAmount);
            outputTotal += net;
            AddClearing(lines, account.Key.AccountId, net, settlement.Currency, $"{label}: {account.Key.AccountCode}");
        }

        var inputTotal = 0m;
        foreach (var account in inputs.GroupBy(r => (r.AccountId, r.AccountCode)))
        {
            var net = account.Sum(r => r.InputAmount);
            inputTotal += net;
            AddClearing(lines, account.Key.AccountId, -net, settlement.Currency, $"{label}: {account.Key.AccountCode}");
        }

        if (lines.Count == 0)
        {
            throw TaxSettlementErrors.Refuse("period", "There is no VAT to settle in the period.");
        }

        // The quarterly interest is booked with the settlement (Laravel "registerInLedger"): the settlement account then holds the
        // whole amount owed to the tax authority, which is what the periodic communications and the payment refer to.
        var interest = settlement.InterestAmount;
        if (interest > 0m)
        {
            var interestAccount = await InterestAccountAsync(values, cancellationToken).ConfigureAwait(false);
            lines.Add(Debit(interestAccount, interest, settlement.Currency, label + ": interest"));
        }

        var owed = outputTotal - inputTotal + interest;
        if (owed > 0m)
        {
            lines.Add(Credit(settlementAccount, owed, settlement.Currency, label));
        }
        else if (owed < 0m)
        {
            lines.Add(Debit(settlementAccount, -owed, settlement.Currency, label));
        }

        var period = await periods.ForDateAsync(settlement.PeriodTo, cancellationToken).ConfigureAwait(false);
        var posted = await posting.CreateAndPostAsync(
            new JournalPostingRequest
            {
                FiscalPeriodId = period.Id,
                PostingDate = settlement.PeriodTo,
                DocumentDate = settlement.PeriodTo,
                Description = label,
                SourceDocumentType = JournalTypes.VatSettlementSource,
                SourceDocumentId = settlement.Id,
                DocumentNumber = settlement.SettlementPeriod,
                Lines = lines,
            },
            actor.Id,
            cancellationToken).ConfigureAwait(false);
        settlement.MarkPosted(posted.Entry.Id, actor.UtcNow, actor.Id);
        return posted;
    }

    private async Task PayCoreAsync(VatSettlement settlement, DateOnly paymentDate, Guid? bankAccountId, CancellationToken cancellationToken)
    {
        if (!string.Equals(settlement.Status, VatSettlementStatuses.Posted, StringComparison.Ordinal))
        {
            throw TaxSettlementErrors.NotPostedYet(settlement.Status);
        }

        Guid? journalId = null;
        if (bankAccountId is { } bank)
        {
            if (!await accounts.AnyAsync(a => a.Id == bank, cancellationToken).ConfigureAwait(false))
            {
                throw TaxSettlementErrors.Refuse("bank_account_id", "The selected bank account id is invalid.");
            }

            if (settlement.PayableAmount > 0m)
            {
                journalId = await PostPaymentAsync(settlement, paymentDate, bank, cancellationToken).ConfigureAwait(false);
            }
        }

        settlement.MarkPaid(paymentDate, actor.UtcNow, actor.Id, journalId);
    }

    private async Task<Guid> PostPaymentAsync(VatSettlement settlement, DateOnly paymentDate, Guid bankAccount, CancellationToken cancellationToken)
    {
        var values = await ValuesAsync(cancellationToken).ConfigureAwait(false);
        var settlementAccount = await SettlementAccountAsync(values, cancellationToken).ConfigureAwait(false);
        var label = $"VAT settlement payment {settlement.SettlementPeriod}";
        var amount = settlement.PayableAmount;
        List<JournalPostingLine> lines = [Debit(settlementAccount, amount, settlement.Currency, label), Credit(bankAccount, amount, settlement.Currency, label)];
        var period = await periods.ForDateAsync(paymentDate, cancellationToken).ConfigureAwait(false);
        var posted = await posting.CreateAndPostAsync(
            new JournalPostingRequest
            {
                FiscalPeriodId = period.Id,
                PostingDate = paymentDate,
                DocumentDate = paymentDate,
                Description = label,
                SourceDocumentType = JournalTypes.VatSettlementPaymentSource,
                SourceDocumentId = settlement.Id,
                DocumentNumber = settlement.SettlementPeriod,
                Lines = lines,
            },
            actor.Id,
            cancellationToken).ConfigureAwait(false);
        return posted.Entry.Id;
    }

    private async Task<VatTaxSettingValues> ValuesAsync(CancellationToken cancellationToken) =>
        ((await settings.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).FirstOrDefault() ?? new VatTaxSetting()).ToValues();

    /// <summary>
    /// The expense account of the quarterly interest: the configured one, else the account with the default code, created on first
    /// use (Laravel "VatAccountResolver::interestExpenseAccountId"). A new account is saved at once, inside the transaction of the
    /// caller, because the posting engine reads the accounts from the store.
    /// </summary>
    /// <param name="values">The VAT settings.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The account identifier.</returns>
    private async Task<Guid> InterestAccountAsync(VatTaxSettingValues values, CancellationToken cancellationToken)
    {
        if (values.InterestExpenseAccountId is { } configured)
        {
            return configured;
        }

        var existing = (await accounts.ListAsync(a => a.AccountCode == DefaultInterestAccountCode, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (existing is not null)
        {
            return existing.Id;
        }

        var created = new LedgerAccount(DefaultInterestAccountCode, DefaultInterestAccountName, LedgerAccountTypes.Expense, NormalBalances.Debit);
        created.SetAccountClass(LedgerAccountTypes.Expense);
        await accounts.AddAsync(created, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return created.Id;
    }

    private async Task<Guid> SettlementAccountAsync(VatTaxSettingValues values, CancellationToken cancellationToken)
    {
        return values.SettlementAccountId is not { } id || !await accounts.AnyAsync(a => a.Id == id, cancellationToken).ConfigureAwait(false)
            ? throw TaxSettlementErrors.Refuse("settlement_account_id", "Configure the VAT settlement account in the VAT settings.")
            : id;
    }
}
