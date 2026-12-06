// <copyright file="IssueDeferredInvoiceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Issues one deferred invoice for several delivery notes of the same customer (Laravel "OrderBillingController@deferred").
/// </summary>
public sealed record IssueDeferredInvoiceCommand : ICommand<InvoiceDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the identifiers of the delivery notes (UUID text; one to 200, distinct, of the active tenant).
    /// </summary>
    public Optional<IReadOnlyList<string>?> DeliveryNoteIds { get; init; }

    /// <summary>
    /// Gets what the caller states for the header of the invoice.
    /// </summary>
    public BillingOverrides Overrides { get; init; } = BillingOverrides.None;
}
