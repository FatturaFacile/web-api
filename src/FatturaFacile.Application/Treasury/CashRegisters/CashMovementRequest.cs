// <copyright file="CashMovementRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.CashRegisters;

/// <summary>
/// A receipt or a payment to record on a cash register.
/// </summary>
/// <param name="CashRegisterId">The cash register.</param>
/// <param name="Date">The day of the movement.</param>
/// <param name="Direction">The direction: in or out.</param>
/// <param name="PaymentMethod">The payment method: cash or cheque.</param>
/// <param name="Amount">The amount, greater than zero.</param>
/// <param name="CounterAccountId">The ledger account of the other side of the movement.</param>
/// <param name="Description">The description.</param>
/// <param name="Reference">The reference, if any.</param>
/// <param name="IdempotencyKey">The client key.</param>
public sealed record CashMovementRequest(
    Guid CashRegisterId,
    DateOnly Date,
    string Direction,
    string PaymentMethod,
    decimal Amount,
    Guid CounterAccountId,
    string Description,
    string? Reference,
    string IdempotencyKey);
