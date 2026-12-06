// <copyright file="BillSalesOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Invoices a sales order from the invoicing module (Laravel "InvoiceController@fromOrder"): in full or only for the quantities
/// requested, with what the caller states for the header of the invoice.
/// </summary>
/// <param name="OrderId">The order identifier.</param>
public sealed record BillSalesOrderCommand(Guid OrderId) : ICommand<InvoiceDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets what the caller states for the header of the invoice.
    /// </summary>
    public BillingOverrides Overrides { get; init; } = BillingOverrides.None;

    /// <summary>
    /// Gets the quantities to invoice; absent invoices everything still open.
    /// </summary>
    public Optional<IReadOnlyList<RequestedOrderLine>?> Lines { get; init; }
}
