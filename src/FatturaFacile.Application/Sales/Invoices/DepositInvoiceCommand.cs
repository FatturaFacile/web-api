// <copyright file="DepositInvoiceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Issues a down-payment invoice for a percentage of a sales order ("POST /api/v1/sales/orders/{id}/deposit-invoice",
/// Laravel "DepositInvoiceRequest").
/// </summary>
/// <param name="OrderId">The order identifier.</param>
public sealed record DepositInvoiceCommand(Guid OrderId) : ICommand<InvoiceDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the share of the net total of the order to invoice (required, greater than zero, at most 100).
    /// </summary>
    public Optional<decimal?> Percentage { get; init; }
}
