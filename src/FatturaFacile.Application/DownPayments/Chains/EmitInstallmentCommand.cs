// <copyright file="EmitInstallmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DownPayments.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DownPayments.Chains;

/// <summary>
/// Emits an installment with its instrument: the advance invoice, the pro-forma advance request, the earnest money receipt or the
/// security deposit receipt.
/// </summary>
/// <param name="ChainId">The chain.</param>
/// <param name="InstallmentId">The installment.</param>
public sealed record EmitInstallmentCommand(Guid ChainId, Guid InstallmentId) : ICommand<EmitResultDto>, ITransactionalRequest
{
    /// <summary>Gets the date of the document; today when omitted.</summary>
    public Optional<DateOnly?> Date { get; init; }

    /// <summary>Gets the due date; the due date of the installment when omitted.</summary>
    public Optional<DateOnly?> DueDate { get; init; }

    /// <summary>Gets the day the money of a deposit came in; the receipt waits for the payment when omitted.</summary>
    public Optional<DateOnly?> PaymentDate { get; init; }

    /// <summary>Gets the account the money of a deposit moves on, "bank" or "cash".</summary>
    public Optional<string?> PaymentAccount { get; init; }
}
