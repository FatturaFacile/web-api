// <copyright file="TransferBankFundsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Treasury.Common;

namespace FatturaFacile.Application.Treasury.Movements;

/// <summary>
/// Moves money between two bank accounts of the company in the same currency ("POST /api/v1/treasury/transfers"). The client key makes
/// a retry return the transfer already recorded.
/// </summary>
public sealed record TransferBankFundsCommand : ICommand<TreasuryMovementResult>, ITransactionalRequest
{
    /// <summary>Gets the bank account the money leaves.</summary>
    public Optional<Guid?> FromBankAccountId { get; init; }

    /// <summary>Gets the bank account the money reaches.</summary>
    public Optional<Guid?> ToBankAccountId { get; init; }

    /// <summary>Gets the amount, greater than zero, with at most two decimals.</summary>
    public Optional<decimal?> Amount { get; init; }

    /// <summary>Gets the day of the transfer.</summary>
    public Optional<DateOnly?> TransferDate { get; init; }

    /// <summary>Gets the description, at most 255 characters.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the client key, at most 100 characters.</summary>
    public Optional<string?> IdempotencyKey { get; init; }
}
