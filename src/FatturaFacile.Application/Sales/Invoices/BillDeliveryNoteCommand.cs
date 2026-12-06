// <copyright file="BillDeliveryNoteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Invoices a delivery note from the invoicing module (Laravel "InvoiceController@fromDeliveryNote") with what the caller
/// states for the header of the invoice.
/// </summary>
/// <param name="NoteId">The delivery note identifier.</param>
public sealed record BillDeliveryNoteCommand(Guid NoteId) : ICommand<InvoiceDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets what the caller states for the header of the invoice.
    /// </summary>
    public BillingOverrides Overrides { get; init; } = BillingOverrides.None;
}
