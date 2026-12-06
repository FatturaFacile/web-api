// <copyright file="DepositInvoiceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Handles <see cref="DepositInvoiceCommand"/>.
/// </summary>
/// <param name="invoicer">The service that invoices an order.</param>
public sealed class DepositInvoiceCommandHandler(SalesOrderInvoicer invoicer) : IRequestHandler<DepositInvoiceCommand, InvoiceDto>
{
    /// <inheritdoc/>
    public Task<InvoiceDto> Handle(DepositInvoiceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return invoicer.DepositAsync(request.OrderId, request.Percentage.Value!.Value, cancellationToken);
    }
}
