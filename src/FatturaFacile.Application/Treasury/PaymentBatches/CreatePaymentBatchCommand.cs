// <copyright file="CreatePaymentBatchCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.PaymentBatches;

/// <summary>
/// Prepares a payment batch: a draft with its credit transfers. Every field is optional on the wire so the validator can answer like the
/// Laravel form request.
/// </summary>
public sealed record CreatePaymentBatchCommand : ICommand<PaymentBatchDto>, ITransactionalRequest
{
    /// <summary>Gets the bank account the payments leave.</summary>
    public Optional<Guid?> BankAccountId { get; init; }

    /// <summary>Gets the reference of the batch, generated when left out.</summary>
    public Optional<string?> BatchReference { get; init; }

    /// <summary>Gets the payment method, a SEPA credit transfer when left out.</summary>
    public Optional<string?> PaymentMethod { get; init; }

    /// <summary>Gets the day the bank executes the payments, today when left out.</summary>
    public Optional<DateOnly?> ExecutionDate { get; init; }

    /// <summary>Gets the currency, the one of the bank account when left out.</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the payments, at least one.</summary>
    public Optional<IReadOnlyList<PaymentLineInput>?> Lines { get; init; }
}
