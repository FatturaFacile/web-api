// <copyright file="PostBankChargeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Treasury.Common;

namespace FatturaFacile.Application.Treasury.Movements;

/// <summary>
/// Books a bank fee, interest income or interest expense on a bank account ("POST /api/v1/treasury/bank-accounts/{id}/charges"). The
/// client key makes a retry return the movement already recorded.
/// </summary>
/// <param name="BankAccountId">The bank account.</param>
public sealed record PostBankChargeCommand(Guid BankAccountId) : ICommand<TreasuryMovementResult>, ITransactionalRequest
{
    /// <summary>Gets the type: bank_fee, interest_income or interest_expense.</summary>
    public Optional<string?> MovementType { get; init; }

    /// <summary>Gets the amount, greater than zero, with at most two decimals.</summary>
    public Optional<decimal?> Amount { get; init; }

    /// <summary>Gets the day of the movement.</summary>
    public Optional<DateOnly?> MovementDate { get; init; }

    /// <summary>Gets the description, at most 255 characters.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the client key, at most 100 characters.</summary>
    public Optional<string?> IdempotencyKey { get; init; }
}
