// <copyright file="TreasuryMovementPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.Movements;

/// <summary>
/// Records and posts the movements of the treasury (Laravel "TreasuryBankMovementService"): an internal transfer between two bank
/// accounts, and a bank fee or interest on one. Each movement is one balanced journal entry on the ledger accounts of the banks, moves
/// the running balances of the bank accounts, and is recorded once per client key: a retry returns the movement already recorded.
/// </summary>
/// <param name="bankAccounts">The bank accounts.</param>
/// <param name="movements">The movements.</param>
/// <param name="poster">The ledger poster.</param>
/// <param name="ledgerAccounts">The ledger accounts of the movements.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class TreasuryMovementPoster(
    IRepository<BankAccount> bankAccounts,
    IRepository<TreasuryBankMovement> movements,
    LedgerSourcePoster poster,
    TreasuryLedgerAccounts ledgerAccounts,
    IUnitOfWork unitOfWork)
{
    /// <summary>
    /// Moves money between two bank accounts of the same currency.
    /// </summary>
    /// <param name="request">The transfer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The movement, and whether it was recorded now.</returns>
    public Task<TreasuryMovementResult> TransferAsync(TreasuryTransfer request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return TransferCoreAsync(request, cancellationToken);
    }

    /// <summary>
    /// Books a bank fee or interest on a bank account.
    /// </summary>
    /// <param name="request">The charge.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The movement, and whether it was recorded now.</returns>
    public Task<TreasuryMovementResult> ChargeAsync(TreasuryCharge request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ChargeCoreAsync(request, cancellationToken);
    }

    private static JournalPostingLine Line(Guid account, decimal debit, decimal credit, string description, string currency) =>
        new() { AccountId = account, DebitAmount = debit, CreditAmount = credit, Currency = currency, Description = description };

    private async Task SaveAsync(CancellationToken cancellationToken)
    {
        try
        {
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (UniqueConstraintViolationException)
        {
            // Another request with the same client key won the race: the unique index refused this one. The transaction is lost (on
            // PostgreSQL it is aborted), so the answer is a 409 and the retry returns the movement the winner recorded.
            throw TreasuryErrors.KeyInProgress();
        }
    }

    private async Task<TreasuryMovementResult?> ExistingAsync(string key, CancellationToken cancellationToken)
    {
        var found = await movements.ListAsync(m => m.IdempotencyKey == key, cancellationToken).ConfigureAwait(false);
        return found.FirstOrDefault() is { } existing ? new TreasuryMovementResult(TreasuryPresenter.Present(existing), Created: false) : null;
    }

    private async Task<TreasuryMovementResult> TransferCoreAsync(TreasuryTransfer request, CancellationToken cancellationToken)
    {
        if (await ExistingAsync(request.IdempotencyKey, cancellationToken).ConfigureAwait(false) is { } existing)
        {
            return existing;
        }

        if (request.FromBankAccountId == request.ToBankAccountId)
        {
            throw TreasuryErrors.TransferSameAccount();
        }

        var accounts = await bankAccounts.ListAsync(a => (a.Id == request.FromBankAccountId || a.Id == request.ToBankAccountId) && a.IsActive, cancellationToken).ConfigureAwait(false);
        var from = accounts.FirstOrDefault(a => a.Id == request.FromBankAccountId);
        var to = accounts.FirstOrDefault(a => a.Id == request.ToBankAccountId);
        if (from is null || to is null)
        {
            throw TreasuryErrors.TransferAccountsInactive();
        }

        if (!string.Equals(from.Currency, to.Currency, StringComparison.Ordinal))
        {
            throw TreasuryErrors.TransferCurrency();
        }

        var amount = Math.Round(request.Amount, 2, MidpointRounding.AwayFromZero);
        var description = request.Description ?? $"Transfer {from.Iban} > {to.Iban}";
        var toLedger = TreasuryLedgerAccounts.BankOf(to, "to_bank_account_id");
        var fromLedger = TreasuryLedgerAccounts.BankOf(from, "from_bank_account_id");
        var movement = new TreasuryBankMovement(TreasuryMovementTypes.Transfer, from.Id, to.Id, amount, from.Currency, request.Date, request.IdempotencyKey);
        movement.Describe(description);
        movement.EnsureIdentity();
        await movements.AddAsync(movement, cancellationToken).ConfigureAwait(false);
        var posted = await poster.PostAsync(
            new SourcePosting(
                JournalTypes.TreasuryTransferSource,
                movement.Id,
                request.Date,
                movement.Description,
                [Line(toLedger, amount, 0m, movement.Description, to.Currency), Line(fromLedger, 0m, amount, movement.Description, from.Currency)],
                EntryNumber: SourcePosting.NewEntryNumber("TRF")),
            cancellationToken).ConfigureAwait(false);
        from.ApplyMovement(-amount);
        to.ApplyMovement(amount);
        bankAccounts.Update(from);
        bankAccounts.Update(to);
        movement.LinkJournal(posted.Entry.Id);
        await SaveAsync(cancellationToken).ConfigureAwait(false);
        return new TreasuryMovementResult(TreasuryPresenter.Present(movement), Created: true);
    }

    private async Task<TreasuryMovementResult> ChargeCoreAsync(TreasuryCharge request, CancellationToken cancellationToken)
    {
        if (await ExistingAsync(request.IdempotencyKey, cancellationToken).ConfigureAwait(false) is { } existing)
        {
            return existing;
        }

        var account = await bankAccounts.GetByIdAsync(request.BankAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw TreasuryErrors.BankAccountNotFound();
        if (!account.IsActive)
        {
            throw TreasuryErrors.BankAccountInactive();
        }

        var counter = await ledgerAccounts.ForChargeAsync(request.MovementType, cancellationToken).ConfigureAwait(false);
        var bank = TreasuryLedgerAccounts.BankOf(account, "bank_account_id");
        var amount = Math.Round(request.Amount, 2, MidpointRounding.AwayFromZero);
        var label = request.MovementType.Replace('_', ' ');
        var description = request.Description ?? $"{char.ToUpperInvariant(label[0])}{label[1..]} {account.Iban}";
        var movement = new TreasuryBankMovement(request.MovementType, account.Id, counterBankAccountId: null, amount, account.Currency, request.Date, request.IdempotencyKey);
        movement.Describe(description);
        movement.EnsureIdentity();
        await movements.AddAsync(movement, cancellationToken).ConfigureAwait(false);
        var isIncome = string.Equals(request.MovementType, TreasuryMovementTypes.InterestIncome, StringComparison.Ordinal);
        var debit = isIncome ? bank : counter;
        var credit = isIncome ? counter : bank;
        var posted = await poster.PostAsync(
            new SourcePosting(
                JournalTypes.TreasuryChargeSourcePrefix + request.MovementType,
                movement.Id,
                request.Date,
                movement.Description,
                [Line(debit, amount, 0m, movement.Description, account.Currency), Line(credit, 0m, amount, movement.Description, account.Currency)],
                EntryNumber: SourcePosting.NewEntryNumber("BNK")),
            cancellationToken).ConfigureAwait(false);
        account.ApplyMovement(isIncome ? amount : -amount);
        bankAccounts.Update(account);
        movement.LinkJournal(posted.Entry.Id);
        await SaveAsync(cancellationToken).ConfigureAwait(false);
        return new TreasuryMovementResult(TreasuryPresenter.Present(movement), Created: true);
    }
}
