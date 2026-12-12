// <copyright file="CashMovementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.CashRegisters;

/// <summary>
/// A receipt or a payment of a cash register as the API shows it (Laravel "CashMovementResource").
/// </summary>
/// <param name="Id">The movement.</param>
/// <param name="CashRegisterId">The cash register.</param>
/// <param name="MovementDate">The day of the movement.</param>
/// <param name="Direction">The direction: in or out.</param>
/// <param name="PaymentMethod">The payment method: cash or cheque.</param>
/// <param name="Amount">The amount.</param>
/// <param name="CounterAccountId">The ledger account of the other side of the movement.</param>
/// <param name="Description">The description.</param>
/// <param name="Reference">The reference.</param>
/// <param name="JournalEntryId">The journal entry of the movement.</param>
public sealed record CashMovementDto(
    Guid Id,
    Guid CashRegisterId,
    DateOnly MovementDate,
    string Direction,
    string PaymentMethod,
    decimal Amount,
    Guid CounterAccountId,
    string Description,
    string? Reference,
    Guid? JournalEntryId);
