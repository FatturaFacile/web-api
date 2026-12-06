// <copyright file="RejectPaymentRunCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// The CFO rejects a payment run: its items are free again.
/// </summary>
/// <param name="Id">The run.</param>
public sealed record RejectPaymentRunCommand(Guid Id) : ICommand<PaymentRunDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the reason of the rejection.
    /// </summary>
    public Optional<string?> Reason { get; init; }
}
