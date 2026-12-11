// <copyright file="DepositJournal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.DownPayments;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// Posts the ledger entries of the deposits of a chain that no invoice posts by itself (Laravel "ChainJournal"): the receipt of the
/// money, the imputation to the price, the forfeiture on breach and the refund. Each entry goes through <see cref="LedgerSourcePoster"/>,
/// so a deposit books each step once.
/// </summary>
/// <param name="poster">The ledger source poster.</param>
/// <param name="accounts">The accounts of a money movement.</param>
public sealed class DepositJournal(LedgerSourcePoster poster, LedgerDefaultAccounts accounts)
{
    /// <summary>The code of the deposits received, a liability outside the VAT scope.</summary>
    public const string CustomerDepositsCode = "2250";

    /// <summary>The code of the income of the deposits forfeited on breach.</summary>
    public const string ForfeitureIncomeCode = "4820";

    /// <summary>The code of the expense of the penalty of a double refund.</summary>
    public const string PenaltyExpenseCode = "6830";

    private const string StampPayableCode = "2240";

    private const string EntryPrefix = "DPC";

    /// <summary>Posts the receipt of the money: money in against deposits received, and the stamp duty of the receipt.</summary>
    /// <param name="chain">The chain.</param>
    /// <param name="deposit">The deposit.</param>
    /// <param name="date">The day the money came in.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ledger entry.</returns>
    public Task<Guid> CollectAsync(DownPaymentChain chain, EarnestAndSecurityDeposit deposit, DateOnly date, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(chain);
        ArgumentNullException.ThrowIfNull(deposit);
        return CollectCoreAsync(chain, deposit, date, cancellationToken);
    }

    /// <summary>Posts the imputation of a deposit to the price: the deposits received settle the receivable of the advance invoice.</summary>
    /// <param name="chain">The chain.</param>
    /// <param name="deposit">The deposit.</param>
    /// <param name="date">The day of the imputation.</param>
    /// <param name="advance">The advance invoice the deposit became.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ledger entry.</returns>
    public Task<Guid> ImputeAsync(DownPaymentChain chain, EarnestAndSecurityDeposit deposit, DateOnly date, Invoice advance, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(advance);
        ArgumentNullException.ThrowIfNull(chain);
        ArgumentNullException.ThrowIfNull(deposit);
        return ImputeCoreAsync(chain, deposit, date, advance, cancellationToken);
    }

    /// <summary>Posts the forfeiture of a deposit on breach: the liability becomes income outside the VAT scope.</summary>
    /// <param name="chain">The chain.</param>
    /// <param name="deposit">The deposit.</param>
    /// <param name="date">The day of the forfeiture.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ledger entry.</returns>
    public Task<Guid> ForfeitAsync(DownPaymentChain chain, EarnestAndSecurityDeposit deposit, DateOnly date, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(chain);
        ArgumentNullException.ThrowIfNull(deposit);
        return ForfeitCoreAsync(chain, deposit, date, cancellationToken);
    }

    /// <summary>Posts the refund of a deposit, single or double (Art. 1385 par. 2 c.c.: the party that received the earnest money and withdraws returns the double).</summary>
    /// <param name="chain">The chain.</param>
    /// <param name="deposit">The deposit.</param>
    /// <param name="date">The day of the refund.</param>
    /// <param name="doubled">Whether the double is paid back.</param>
    /// <param name="paymentAccount">The account the money leaves from.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ledger entry.</returns>
    public Task<Guid> RefundAsync(DownPaymentChain chain, EarnestAndSecurityDeposit deposit, DateOnly date, bool doubled, string paymentAccount, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(chain);
        ArgumentNullException.ThrowIfNull(deposit);
        return RefundCoreAsync(chain, deposit, date, doubled, paymentAccount, cancellationToken);
    }

    private static JournalPostingLine Line(Guid account, decimal debit, decimal credit, string currency, string description) =>
        new() { AccountId = account, DebitAmount = debit, CreditAmount = credit, Currency = currency, Description = description };

    private Task<Guid> DepositsAccountAsync(CancellationToken cancellationToken) =>
        accounts.LiabilityAsync(CustomerDepositsCode, "Caparre e depositi ricevuti (Customer deposits received)", cancellationToken);

    private Task<Guid> MoneyAsync(DownPaymentChain chain, string paymentAccount, CancellationToken cancellationToken) =>
        string.Equals(paymentAccount, PaymentAccounts.Cash, StringComparison.Ordinal) ? accounts.CashAsync(cancellationToken) : accounts.BankAsync(chain.Currency, iban: null, cancellationToken);

    private async Task<Guid> PostAsync(string source, EarnestAndSecurityDeposit deposit, DateOnly date, string description, IReadOnlyList<JournalPostingLine> lines, CancellationToken cancellationToken)
    {
        var posted = await poster.PostAsync(
            new SourcePosting(source, deposit.Id, date, description, lines, deposit.ReceiptNumber, SourcePosting.NewEntryNumber(EntryPrefix)),
            cancellationToken).ConfigureAwait(false);
        return posted.Entry.Id;
    }

    private async Task<Guid> CollectCoreAsync(DownPaymentChain chain, EarnestAndSecurityDeposit deposit, DateOnly date, CancellationToken cancellationToken)
    {
        var lines = new List<JournalPostingLine>
        {
            Line(await MoneyAsync(chain, deposit.PaymentAccount, cancellationToken).ConfigureAwait(false), deposit.Amount, 0m, chain.Currency, "Deposit collected: " + deposit.ReceiptNumber),
            Line(await DepositsAccountAsync(cancellationToken).ConfigureAwait(false), 0m, deposit.Amount, chain.Currency, "Deposit received: " + deposit.ReceiptNumber),
        };

        // The virtual stamp duty of the receipt is due to the Treasury and not charged to the customer.
        if (deposit.MarcaDaBolloApplied)
        {
            var stamp = deposit.MarcaDaBolloAmount;
            lines.Add(Line(await accounts.StampDutyExpenseAsync(cancellationToken).ConfigureAwait(false), stamp, 0m, chain.Currency, "Stamp duty of the receipt: " + deposit.ReceiptNumber));
            lines.Add(Line(await accounts.LiabilityAsync(StampPayableCode, "Erario c/imposta di bollo (Stamp duty payable)", cancellationToken).ConfigureAwait(false), 0m, stamp, chain.Currency, "Stamp duty payable: " + deposit.ReceiptNumber));
        }

        return await PostAsync(JournalTypes.DownPaymentDepositSource, deposit, date, "Deposit received " + deposit.ReceiptNumber, lines, cancellationToken).ConfigureAwait(false);
    }

    private async Task<Guid> ImputeCoreAsync(DownPaymentChain chain, EarnestAndSecurityDeposit deposit, DateOnly date, Invoice advance, CancellationToken cancellationToken)
    {
        JournalPostingLine[] lines =
        [
            Line(await DepositsAccountAsync(cancellationToken).ConfigureAwait(false), deposit.Amount, 0m, chain.Currency, "Deposit imputed: " + deposit.ReceiptNumber),
            Line(await accounts.ReceivablesAsync(cancellationToken).ConfigureAwait(false), 0m, deposit.Amount, chain.Currency, "AR settlement by deposit: " + advance.InvoiceNumber) with
            {
                PartnerType = "customer",
                PartnerId = chain.CustomerId,
                SettlesEntryId = advance.JournalEntryId,
            },
        ];
        return await PostAsync(JournalTypes.DownPaymentDepositImputationSource, deposit, date, $"Deposit {deposit.ReceiptNumber} imputed to the price", lines, cancellationToken).ConfigureAwait(false);
    }

    private async Task<Guid> ForfeitCoreAsync(DownPaymentChain chain, EarnestAndSecurityDeposit deposit, DateOnly date, CancellationToken cancellationToken)
    {
        JournalPostingLine[] lines =
        [
            Line(await DepositsAccountAsync(cancellationToken).ConfigureAwait(false), deposit.Amount, 0m, chain.Currency, "Deposit released: " + deposit.ReceiptNumber),
            Line(await accounts.ByCodeAsync(ForfeitureIncomeCode, "Caparre incamerate (Forfeited deposits income)", LedgerAccountTypes.Revenue, NormalBalances.Credit, cancellationToken).ConfigureAwait(false), 0m, deposit.Amount, chain.Currency, "Compensation outside the VAT scope: " + deposit.ReceiptNumber),
        ];
        return await PostAsync(JournalTypes.DownPaymentDepositForfeitureSource, deposit, date, $"Deposit {deposit.ReceiptNumber} forfeited for breach", lines, cancellationToken).ConfigureAwait(false);
    }

    private async Task<Guid> RefundCoreAsync(DownPaymentChain chain, EarnestAndSecurityDeposit deposit, DateOnly date, bool doubled, string paymentAccount, CancellationToken cancellationToken)
    {
        var paid = doubled ? deposit.Amount * 2m : deposit.Amount;
        var lines = new List<JournalPostingLine>
        {
            Line(await DepositsAccountAsync(cancellationToken).ConfigureAwait(false), deposit.Amount, 0m, chain.Currency, "Deposit refunded: " + deposit.ReceiptNumber),
        };
        if (doubled)
        {
            lines.Add(Line(await accounts.ByCodeAsync(PenaltyExpenseCode, "Penali per restituzione doppia (Deposit penalties)", LedgerAccountTypes.Expense, NormalBalances.Debit, cancellationToken).ConfigureAwait(false), deposit.Amount, 0m, chain.Currency, "Penalty of the double refund: " + deposit.ReceiptNumber));
        }

        lines.Add(Line(await MoneyAsync(chain, paymentAccount, cancellationToken).ConfigureAwait(false), 0m, paid, chain.Currency, "Refund paid: " + deposit.ReceiptNumber));
        return await PostAsync(JournalTypes.DownPaymentDepositRefundSource, deposit, date, $"Deposit {deposit.ReceiptNumber} refunded", lines, cancellationToken).ConfigureAwait(false);
    }
}
