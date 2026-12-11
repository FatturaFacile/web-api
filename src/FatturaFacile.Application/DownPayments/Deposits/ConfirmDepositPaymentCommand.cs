// <copyright file="ConfirmDepositPaymentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DownPayments.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DownPayments.Deposits;

/// <summary>
/// Records the payment of the receipt of a deposit: the deposit is held and its liability is posted.
/// </summary>
/// <param name="ChainId">The chain.</param>
/// <param name="DepositId">The deposit.</param>
public sealed record ConfirmDepositPaymentCommand(Guid ChainId, Guid DepositId) : ICommand<DepositDto>, ITransactionalRequest
{
    /// <summary>Gets the day the money came in (required, not in the future).</summary>
    public Optional<DateOnly?> PaidAt { get; init; }

    /// <summary>Gets the reference of the payment.</summary>
    public Optional<string?> Reference { get; init; }

    /// <summary>Gets the payment method code.</summary>
    public Optional<string?> PaymentMethod { get; init; }

    /// <summary>Gets the account the money moves on, "bank" or "cash".</summary>
    public Optional<string?> PaymentAccount { get; init; }
}
