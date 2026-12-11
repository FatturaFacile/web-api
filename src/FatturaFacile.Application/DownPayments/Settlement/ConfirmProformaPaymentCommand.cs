// <copyright file="ConfirmProformaPaymentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DownPayments.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DownPayments.Settlement;

/// <summary>
/// Confirms the payment of a pro-forma advance request: the request becomes the advance invoice dated on the payment day and the
/// collection is recorded against it.
/// </summary>
/// <param name="ChainId">The chain.</param>
/// <param name="LinkId">The link of the pro-forma request.</param>
public sealed record ConfirmProformaPaymentCommand(Guid ChainId, Guid LinkId) : ICommand<ChainDetailDto>, ITransactionalRequest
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
