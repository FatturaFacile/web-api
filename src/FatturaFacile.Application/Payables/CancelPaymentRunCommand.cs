// <copyright file="CancelPaymentRunCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Cancels a payment run that was not executed: its items are free again.
/// </summary>
/// <param name="Id">The run.</param>
public sealed record CancelPaymentRunCommand(Guid Id) : ICommand<PaymentRunDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the reason of the cancellation.
    /// </summary>
    public Optional<string?> Reason { get; init; }
}
