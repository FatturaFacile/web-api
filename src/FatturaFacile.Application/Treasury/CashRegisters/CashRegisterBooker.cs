// <copyright file="CashRegisterBooker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.CashRegisters;

/// <summary>
/// Records and posts the receipts and payments of the cash registers and closes their days (Laravel "CashRegisterService"). Each
/// movement is one balanced journal entry between the ledger account of the register and the counter account, and is recorded once per
/// client key: a retry returns the movement already recorded. A closing books the difference between the cash counted and the cash
/// the books expect on the account the banking preferences name.
/// </summary>
/// <param name="registers">The cash registers.</param>
/// <param name="movements">The movements.</param>
/// <param name="closings">The closings.</param>
/// <param name="poster">The ledger poster.</param>
/// <param name="ledgerAccounts">The ledger accounts of the treasury.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CashRegisterBooker(
    IRepository<CashRegister> registers,
    IRepository<CashMovement> movements,
    IRepository<CashClosing> closings,
    LedgerSourcePoster poster,
    TreasuryLedgerAccounts ledgerAccounts,
    IUnitOfWork unitOfWork)
{
    /// <summary>The preference that names the ledger account of the cash differences.</summary>
    public const string DifferenceAccountSetting = "cash_difference_account_code";

    /// <summary>
    /// Records a receipt or a payment.
    /// </summary>
    /// <param name="request">The movement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The movement, and whether it was recorded now.</returns>
    public Task<CashMovementResult> RecordAsync(CashMovementRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return RecordCoreAsync(request, cancellationToken);
    }

    /// <summary>
    /// Closes a day of a cash register.
    /// </summary>
    /// <param name="request">The closing.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The closing of the day.</returns>
    public Task<CashClosingDto> CloseAsync(CashClosingRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return CloseCoreAsync(request, cancellationToken);
    }

    private static void AssertOpenDay(CashRegister register, DateOnly day)
    {
        if (!register.IsActive)
        {
            throw TreasuryErrors.CashRegisterInactive();
        }

        if (register.IsClosedOn(day))
        {
            throw TreasuryErrors.CashDayClosed(register.LastClosedDate!.Value);
        }
    }

    private static JournalPostingLine Line(Guid account, decimal debit, decimal credit, string description, string currency) =>
        new() { AccountId = account, DebitAmount = debit, CreditAmount = credit, Currency = currency, Description = description };

    private static string DocumentNumber(string text) =>
        text.Length > JournalTypes.EntryNumberMaxLength ? text[..JournalTypes.EntryNumberMaxLength] : text;

    private async Task<CashMovement?> ExistingAsync(string key, CancellationToken cancellationToken)
    {
        var found = await movements.ListAsync(m => m.IdempotencyKey == key, cancellationToken).ConfigureAwait(false);
        return found.FirstOrDefault();
    }

    private async Task<CashMovementResult> RecordCoreAsync(CashMovementRequest request, CancellationToken cancellationToken)
    {
        var register = await registers.GetByIdAsync(request.CashRegisterId, cancellationToken).ConfigureAwait(false)
            ?? throw TreasuryErrors.CashRegisterNotFound();
        if (await ExistingAsync(request.IdempotencyKey, cancellationToken).ConfigureAwait(false) is { } existing)
        {
            return new CashMovementResult(CashRegisterPresenter.Present(existing), Created: false);
        }

        AssertOpenDay(register, request.Date);
        var amount = Math.Round(request.Amount, 2, MidpointRounding.AwayFromZero);
        var isReceipt = string.Equals(request.Direction, CashMovementDirections.In, StringComparison.Ordinal);
        var balance = register.CurrentBalance + (isReceipt ? amount : -amount);
        if (balance < 0m)
        {
            throw TreasuryErrors.CashNotEnough();
        }

        var cash = await ledgerAccounts.ByIdAsync(register.GlAccountId, "cash_register", cancellationToken).ConfigureAwait(false);
        var counter = await ledgerAccounts.ByIdAsync(request.CounterAccountId, "counter_account_id", cancellationToken).ConfigureAwait(false);
        var movement = new CashMovement(register.Id, request.Date, request.Direction, request.PaymentMethod, amount, counter, request.Description, request.Reference, request.IdempotencyKey);
        movement.EnsureIdentity();
        await movements.AddAsync(movement, cancellationToken).ConfigureAwait(false);
        IReadOnlyList<JournalPostingLine> entryLines = isReceipt
            ? [Line(cash, amount, 0m, request.Description, register.Currency), Line(counter, 0m, amount, request.Description, register.Currency)]
            : [Line(counter, amount, 0m, request.Description, register.Currency), Line(cash, 0m, amount, request.Description, register.Currency)];
        var source = new SourcePosting(
            JournalTypes.TreasuryCashMovementSource,
            movement.Id,
            request.Date,
            $"Cash {register.Code}: {request.Description}",
            entryLines,
            DocumentNumber(request.Reference ?? register.Code),
            SourcePosting.NewEntryNumber("CSH"));
        var posted = await poster.PostAsync(source, cancellationToken).ConfigureAwait(false);
        movement.LinkJournal(posted.Entry.Id);
        register.ApplyMovement(isReceipt ? amount : -amount);
        registers.Update(register);
        await SaveAsync(cancellationToken).ConfigureAwait(false);
        return new CashMovementResult(CashRegisterPresenter.Present(movement), Created: true);
    }

    private async Task<CashClosingDto> CloseCoreAsync(CashClosingRequest request, CancellationToken cancellationToken)
    {
        var register = await registers.GetByIdAsync(request.CashRegisterId, cancellationToken).ConfigureAwait(false)
            ?? throw TreasuryErrors.CashRegisterNotFound();
        var day = request.Date;
        AssertOpenDay(register, day);
        var registerId = register.Id;
        if (await movements.AnyAsync(m => m.CashRegisterId == registerId && m.MovementDate > day, cancellationToken).ConfigureAwait(false))
        {
            throw TreasuryErrors.CashClosingOutOfOrder();
        }

        var ofTheDay = await movements.ListAsync(m => m.CashRegisterId == registerId && m.MovementDate == day, cancellationToken).ConfigureAwait(false);
        var totalIn = ofTheDay.Where(m => string.Equals(m.Direction, CashMovementDirections.In, StringComparison.Ordinal)).Sum(m => m.Amount);
        var totalOut = ofTheDay.Where(m => string.Equals(m.Direction, CashMovementDirections.Out, StringComparison.Ordinal)).Sum(m => m.Amount);
        var expected = register.CurrentBalance;
        var counted = Math.Round(request.CountedBalance, 2, MidpointRounding.AwayFromZero);
        var closing = new CashClosing(registerId, day, expected + totalOut - totalIn, totalIn, totalOut, expected, counted, request.Notes);
        closing.EnsureIdentity();
        await closings.AddAsync(closing, cancellationToken).ConfigureAwait(false);
        if (closing.Difference != 0m)
        {
            await BookDifferenceAsync(register, closing, cancellationToken).ConfigureAwait(false);
        }

        register.CloseDay(day, counted);
        registers.Update(register);
        await SaveAsync(cancellationToken).ConfigureAwait(false);
        return CashRegisterPresenter.Present(closing);
    }

    private async Task BookDifferenceAsync(CashRegister register, CashClosing closing, CancellationToken cancellationToken)
    {
        var differenceAccount = await ledgerAccounts.ConfiguredAsync(DifferenceAccountSetting, "counted_balance", cancellationToken).ConfigureAwait(false);
        var cash = await ledgerAccounts.ByIdAsync(register.GlAccountId, "cash_register", cancellationToken).ConfigureAwait(false);
        var absolute = Math.Abs(closing.Difference);
        var label = $"Cash difference {register.Code} {closing.ClosingDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}";
        var isSurplus = closing.Difference > 0m;
        IReadOnlyList<JournalPostingLine> entryLines = isSurplus
            ? [Line(cash, absolute, 0m, label, register.Currency), Line(differenceAccount, 0m, absolute, label, register.Currency)]
            : [Line(differenceAccount, absolute, 0m, label, register.Currency), Line(cash, 0m, absolute, label, register.Currency)];
        var source = new SourcePosting(
            JournalTypes.TreasuryCashDifferenceSource,
            closing.Id,
            closing.ClosingDate,
            label,
            entryLines,
            DocumentNumber(register.Code),
            SourcePosting.NewEntryNumber("CSD"));
        var posted = await poster.PostAsync(source, cancellationToken).ConfigureAwait(false);
        closing.LinkDifferenceJournal(posted.Entry.Id);
    }

    private async Task SaveAsync(CancellationToken cancellationToken)
    {
        try
        {
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (UniqueConstraintViolationException)
        {
            throw TreasuryErrors.KeyInProgress();
        }
    }
}
