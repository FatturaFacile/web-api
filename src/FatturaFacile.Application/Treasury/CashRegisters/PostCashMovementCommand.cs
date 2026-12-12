// <copyright file="PostCashMovementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.CashRegisters;

/// <summary>
/// Records a receipt or a payment on a cash register ("POST /api/v1/treasury/cash-registers/{id}/movements"). The client key makes a
/// retry return the movement already recorded.
/// </summary>
/// <param name="CashRegisterId">The cash register.</param>
public sealed record PostCashMovementCommand(Guid CashRegisterId) : ICommand<CashMovementResult>, ITransactionalRequest
{
    /// <summary>Gets the day of the movement, not after today.</summary>
    public Optional<DateOnly?> MovementDate { get; init; }

    /// <summary>Gets the direction: in (a receipt) or out (a payment).</summary>
    public Optional<string?> Direction { get; init; }

    /// <summary>Gets the payment method: cash or cheque; cash when not sent.</summary>
    public Optional<string?> PaymentMethod { get; init; }

    /// <summary>Gets the amount, greater than zero, with at most two decimals.</summary>
    public Optional<decimal?> Amount { get; init; }

    /// <summary>Gets the ledger account of the other side of the movement.</summary>
    public Optional<Guid?> CounterAccountId { get; init; }

    /// <summary>Gets the description, at most 255 characters.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the reference, at most 100 characters.</summary>
    public Optional<string?> Reference { get; init; }

    /// <summary>Gets the client key, at most 100 characters.</summary>
    public Optional<string?> IdempotencyKey { get; init; }
}
