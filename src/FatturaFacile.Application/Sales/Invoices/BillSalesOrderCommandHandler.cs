// <copyright file="BillSalesOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Handles <see cref="BillSalesOrderCommand"/>.
/// </summary>
/// <param name="invoicer">The sales order invoicer.</param>
public sealed class BillSalesOrderCommandHandler(SalesOrderInvoicer invoicer) : IRequestHandler<BillSalesOrderCommand, InvoiceDto>
{
    /// <inheritdoc />
    public Task<InvoiceDto> Handle(BillSalesOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return invoicer.InvoiceAsync(request.OrderId, request.Overrides, request.Lines.Value, cancellationToken);
    }
}
