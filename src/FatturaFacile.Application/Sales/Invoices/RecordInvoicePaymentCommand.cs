// <copyright file="RecordInvoicePaymentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Records an incoming payment against an invoice ("POST /api/v1/sales/invoices/{id}/payments", Laravel
/// "StorePaymentRequest" and "RecordPayment"). The paid total and the payment status of the invoice follow.
/// </summary>
/// <param name="InvoiceId">The invoice identifier.</param>
public sealed record RecordInvoicePaymentCommand(Guid InvoiceId) : ICommand<InvoicePaymentDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the collected amount (required, greater than zero).
    /// </summary>
    public Optional<decimal?> Amount { get; init; }

    /// <summary>
    /// Gets the day the amount was collected (required).
    /// </summary>
    public Optional<DateOnly?> PaidAt { get; init; }

    /// <summary>
    /// Gets the payment method code ("MP01" to "MP23").
    /// </summary>
    public Optional<string?> PaymentMethod { get; init; }

    /// <summary>
    /// Gets the reference of the payment.
    /// </summary>
    public Optional<string?> Reference { get; init; }

    /// <summary>
    /// Gets the notes of the payment.
    /// </summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>
    /// Gets the ledger account of the bank that received the money; without it the receipt books nothing in the ledger.
    /// </summary>
    public Optional<Guid?> BankAccountId { get; init; }
}
