// <copyright file="CashRegisterPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.CashRegisters;

/// <summary>
/// Turns the cash register entities into the shapes the API shows.
/// </summary>
public static class CashRegisterPresenter
{
    /// <summary>
    /// Presents a cash register.
    /// </summary>
    /// <param name="register">The cash register.</param>
    /// <returns>The register as the API shows it.</returns>
    public static CashRegisterDto Present(CashRegister register)
    {
        ArgumentNullException.ThrowIfNull(register);
        return new CashRegisterDto(
            register.Id,
            register.Code,
            register.Name,
            register.Currency,
            register.GlAccountId,
            register.OpeningBalance,
            register.CurrentBalance,
            register.LastClosedDate,
            register.IsActive);
    }

    /// <summary>
    /// Presents a cash movement.
    /// </summary>
    /// <param name="movement">The movement.</param>
    /// <returns>The movement as the API shows it.</returns>
    public static CashMovementDto Present(CashMovement movement)
    {
        ArgumentNullException.ThrowIfNull(movement);
        return new CashMovementDto(
            movement.Id,
            movement.CashRegisterId,
            movement.MovementDate,
            movement.Direction,
            movement.PaymentMethod,
            movement.Amount,
            movement.CounterAccountId,
            movement.Description,
            movement.Reference,
            movement.JournalEntryId);
    }

    /// <summary>
    /// Presents the closing of a day.
    /// </summary>
    /// <param name="closing">The closing.</param>
    /// <returns>The closing as the API shows it.</returns>
    public static CashClosingDto Present(CashClosing closing)
    {
        ArgumentNullException.ThrowIfNull(closing);
        return new CashClosingDto(
            closing.Id,
            closing.CashRegisterId,
            closing.ClosingDate,
            closing.OpeningBalance,
            closing.TotalIn,
            closing.TotalOut,
            closing.ExpectedBalance,
            closing.CountedBalance,
            closing.Difference,
            closing.DifferenceJournalEntryId,
            closing.Notes);
    }
}
