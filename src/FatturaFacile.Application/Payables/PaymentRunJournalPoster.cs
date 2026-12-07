// <copyright file="PaymentRunJournalPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Payables;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Books the ledger entry of an executed payment run (Laravel "RecordSupplierPayment" as called by "PaymentRunService::execute"),
/// one entry per run: each settled supplier document debits the trade payables account (the line settles the open item the posting
/// of the document opened), the cash paid credits the bank account of the run (a ledger account) and the cash discount credits the
/// cash discount received account. Credit note offsets only match payables against payables and book nothing. The entry goes through
/// <see cref="LedgerSourcePoster"/>, so it is booked once per run; a missing bank or role account, fiscal period or lock refuses the
/// execution with a 422 error.
/// </summary>
/// <param name="poster">The ledger source poster.</param>
/// <param name="accounts">The default posting accounts.</param>
public sealed class PaymentRunJournalPoster(LedgerSourcePoster poster, LedgerPostingAccounts accounts) : IPaymentRunJournalPoster
{
    /// <summary>
    /// The message of the refusal when cash leaves but the run names no bank account.
    /// </summary>
    public const string MissingBankAccountMessage = "Choose the bank account (ledger account) of the payment run to post its payments.";

    /// <inheritdoc/>
    public Task<Guid?> PostAsync(PayablePaymentRun run, IReadOnlyList<SettledPayable> settled, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(settled);
        return PostCoreAsync(run, settled, cancellationToken);
    }

    private async Task<Guid?> PostCoreAsync(PayablePaymentRun run, IReadOnlyList<SettledPayable> settled, CancellationToken cancellationToken)
    {
        var paying = settled.Where(s => s.Cash + s.Skonto > 0m).ToList();
        if (paying.Count == 0)
        {
            return null;
        }

        var cash = paying.Sum(s => s.Cash);
        var skonto = paying.Sum(s => s.Skonto);
        var label = $"Payment run {run.RunNumber}";
        var payables = await accounts.RequireAsync(PostingAccountRoles.Payables, cancellationToken).ConfigureAwait(false);
        List<JournalPostingLine> lines = [];
        foreach (var payment in paying)
        {
            lines.Add(new JournalPostingLine
            {
                AccountId = payables.Id,
                DebitAmount = payment.Cash + payment.Skonto,
                Currency = run.Currency,
                Description = label,
                PartnerType = "supplier",
                PartnerId = payment.SupplierId,
                SettlesEntryId = payment.InvoiceJournalEntryId,
            });
        }

        if (cash > 0m)
        {
            var bank = run.BankAccountId ?? throw RequestValidationException.ForField("bank_account_id", MissingBankAccountMessage);
            lines.Add(new JournalPostingLine { AccountId = bank, CreditAmount = cash, Currency = run.Currency, Description = label });
        }

        if (skonto > 0m)
        {
            var discount = await accounts.RequireAsync(PostingAccountRoles.CashDiscountReceived, cancellationToken).ConfigureAwait(false);
            lines.Add(new JournalPostingLine { AccountId = discount.Id, CreditAmount = skonto, Currency = run.Currency, Description = label + ": cash discount" });
        }

        var posted = await poster.PostAsync(new SourcePosting(JournalTypes.SupplierPaymentSource, run.Id, run.ExecutionDate, label, lines, run.RunNumber), cancellationToken).ConfigureAwait(false);
        return posted.Entry.Id;
    }
}
