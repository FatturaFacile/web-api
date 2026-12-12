// <copyright file="TreasuryPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.Common;

/// <summary>
/// Turns the treasury entities into the shapes the API shows.
/// </summary>
public static class TreasuryPresenter
{
    /// <summary>
    /// Presents a bank account.
    /// </summary>
    /// <param name="account">The bank account.</param>
    /// <returns>The account as the API shows it.</returns>
    public static BankAccountDto Present(BankAccount account)
    {
        ArgumentNullException.ThrowIfNull(account);
        return new BankAccountDto(
            account.Id,
            account.TenantId,
            account.BankName,
            account.BranchName,
            account.Iban,
            account.BicSwift,
            account.QrIban,
            account.QrIid,
            account.BesrId,
            account.PreferredPainVersion,
            account.ReconciliationTolerance,
            account.ReconciliationMaxFee,
            account.AccountNumber,
            account.Currency,
            account.AccountType,
            account.GlAccountId,
            account.CurrentBalance,
            account.AvailableBalance,
            account.OverdraftLimit,
            account.CreditLineLimit,
            account.IsDefault,
            account.IsActive,
            account.IsPoolHeader,
            account.CreatedAt,
            account.UpdatedAt);
    }

    /// <summary>
    /// Presents a treasury movement.
    /// </summary>
    /// <param name="movement">The movement.</param>
    /// <returns>The movement as the API shows it.</returns>
    public static TreasuryMovementDto Present(TreasuryBankMovement movement)
    {
        ArgumentNullException.ThrowIfNull(movement);
        return new TreasuryMovementDto(
            movement.Id,
            movement.MovementType,
            movement.BankAccountId,
            movement.CounterBankAccountId,
            movement.Amount,
            movement.Currency,
            movement.MovementDate,
            movement.Description,
            movement.IdempotencyKey,
            movement.JournalEntryId,
            movement.CreatedAt);
    }
}
