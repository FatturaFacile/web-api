// <copyright file="InvoiceSalesOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Handles <see cref="InvoiceSalesOrderCommand"/>.
/// </summary>
/// <param name="invoicer">The service that invoices an order.</param>
public sealed class InvoiceSalesOrderCommandHandler(SalesOrderInvoicer invoicer) : IRequestHandler<InvoiceSalesOrderCommand, InvoiceDto>
{
    /// <inheritdoc/>
    public Task<InvoiceDto> Handle(InvoiceSalesOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return invoicer.InvoiceAsync(request.OrderId, cancellationToken);
    }
}
