// <copyright file="SaveUs1099PaymentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Us1099;

/// <summary>
/// Records a 1099 payment (Laravel "Us1099Controller@storePayment") or updates the supplied fields of one ("updatePayment"); the
/// recipient and the supplier payment of a payment never change.
/// </summary>
/// <param name="Id">The payment to update, or <see langword="null"/> to create one.</param>
public sealed record SaveUs1099PaymentCommand(Guid? Id = null) : ICommand<Us1099PaymentDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the recipient that was paid (required on creation, must exist in the tenant).
    /// </summary>
    public Optional<Guid?> RecipientId { get; init; }

    /// <summary>
    /// Gets the supplier payment the amount is taken from (creation only); the day and the amount default to its own.
    /// </summary>
    public Optional<Guid?> SupplierPaymentId { get; init; }

    /// <summary>
    /// Gets the day of the payment (required on creation without a supplier payment).
    /// </summary>
    public Optional<DateOnly?> PaidOn { get; init; }

    /// <summary>
    /// Gets the amount in dollars, greater than zero (required on creation without a supplier payment).
    /// </summary>
    public Optional<decimal?> Amount { get; init; }

    /// <summary>
    /// Gets the form the payment is reported on (required on creation).
    /// </summary>
    public Optional<string?> FormType { get; init; }

    /// <summary>
    /// Gets the box of the form (required on creation, at most 10 characters).
    /// </summary>
    public Optional<string?> Box { get; init; }

    /// <summary>
    /// Gets the payment method (at most 20 characters).
    /// </summary>
    public Optional<string?> PaymentMethod { get; init; }

    /// <summary>
    /// Gets the reference (at most 120 characters).
    /// </summary>
    public Optional<string?> Reference { get; init; }
}
