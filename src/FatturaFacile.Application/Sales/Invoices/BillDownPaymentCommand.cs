// <copyright file="BillDownPaymentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Issues a down-payment invoice on an order from the invoicing module (Laravel "OrderBillingController@downPayment"): for a
/// percentage of the net total of the order or for a fixed net amount, never both.
/// </summary>
/// <param name="OrderId">The order identifier.</param>
public sealed record BillDownPaymentCommand(Guid OrderId) : ICommand<InvoiceDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the percentage of the net total of the order (greater than zero, at most 100).
    /// </summary>
    public Optional<decimal?> Percentage { get; init; }

    /// <summary>
    /// Gets the fixed net amount (greater than zero, at most two decimals).
    /// </summary>
    public Optional<decimal?> Amount { get; init; }

    /// <summary>
    /// Gets what the caller states for the header of the invoice.
    /// </summary>
    public BillingOverrides Overrides { get; init; } = BillingOverrides.None;
}
