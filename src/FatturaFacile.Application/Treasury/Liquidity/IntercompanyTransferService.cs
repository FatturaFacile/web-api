// <copyright file="IntercompanyTransferService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.Liquidity;

/// <summary>
/// Moves funds between two bank accounts of the group (Laravel "LiquidityManagementService::transferIntercompanyFunds"): the balances move,
/// the transfer is recorded and, when a bank is linked to the ledger, one balanced entry books it on the two banks. The changes are not saved
/// here.
/// </summary>
/// <param name="bankAccounts">The bank accounts.</param>
/// <param name="fundings">The transfers.</param>
/// <param name="poster">The ledger poster.</param>
public sealed class IntercompanyTransferService(IRepository<BankAccount> bankAccounts, IRepository<IntercompanyFunding> fundings, LedgerSourcePoster poster)
{
    /// <summary>
    /// Transfers money from one bank account to another.
    /// </summary>
    /// <param name="source">The bank account the money leaves (tracked by the caller, its balance is moved).</param>
    /// <param name="destination">The bank account the money reaches (its balance is moved).</param>
    /// <param name="amount">The positive amount, in the currency of both.</param>
    /// <param name="date">The day of the transfer.</param>
    /// <param name="interestRate">The intercompany interest rate, as a fraction.</param>
    /// <param name="cashPoolId">The cash pool the transfer sweeps, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The transfer.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The currencies differ, or only one of the banks is linked to the ledger.</exception>
    public Task<IntercompanyFunding> TransferAsync(BankAccount source, BankAccount destination, decimal amount, DateOnly date, decimal interestRate, Guid? cashPoolId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(destination);
        return TransferCoreAsync(source, destination, amount, date, interestRate, cashPoolId, cancellationToken);
    }

    private static JournalPostingLine Line(Guid account, decimal debit, decimal credit, string description, string currency) =>
        new() { AccountId = account, DebitAmount = debit, CreditAmount = credit, Currency = currency, Description = description };

    private async Task<Guid?> PostAsync(IntercompanyFunding funding, BankAccount source, BankAccount destination, CancellationToken cancellationToken)
    {
        if (source.GlAccountId is null && destination.GlAccountId is null)
        {
            return null;
        }

        var label = $"Transfer {source.Iban} > {destination.Iban}";
        var posted = await poster.PostAsync(
            new SourcePosting(
                JournalTypes.TreasuryTransferSource,
                funding.Id,
                funding.TransferDate,
                label,
                [
                    Line(TreasuryLedgerAccounts.BankOf(destination, "destination_bank_account_id"), funding.TransferAmount, 0m, label, destination.Currency),
                    Line(TreasuryLedgerAccounts.BankOf(source, "source_bank_account_id"), 0m, funding.TransferAmount, label, source.Currency),
                ],
                EntryNumber: SourcePosting.NewEntryNumber("TRF")),
            cancellationToken).ConfigureAwait(false);
        return posted.Entry.Id;
    }

    private async Task<IntercompanyFunding> TransferCoreAsync(BankAccount source, BankAccount destination, decimal amount, DateOnly date, decimal interestRate, Guid? cashPoolId, CancellationToken cancellationToken)
    {
        if (!string.Equals(source.Currency, destination.Currency, StringComparison.Ordinal))
        {
            throw LiquidityErrors.IntercompanyCurrency();
        }

        var funding = new IntercompanyFunding(cashPoolId, source.Id, destination.Id, amount, date, interestRate);
        funding.LinkJournalEntry(await PostAsync(funding, source, destination, cancellationToken).ConfigureAwait(false));
        source.ApplyMovement(-amount);
        destination.ApplyMovement(amount);
        bankAccounts.Update(source);
        bankAccounts.Update(destination);
        await fundings.AddAsync(funding, cancellationToken).ConfigureAwait(false);
        return funding;
    }
}
