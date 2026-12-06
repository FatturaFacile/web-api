// <copyright file="BillDownPaymentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Handles <see cref="BillDownPaymentCommand"/>.
/// </summary>
/// <param name="invoicer">The sales order invoicer.</param>
public sealed class BillDownPaymentCommandHandler(SalesOrderInvoicer invoicer) : IRequestHandler<BillDownPaymentCommand, InvoiceDto>
{
    /// <inheritdoc />
    public Task<InvoiceDto> Handle(BillDownPaymentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return invoicer.DepositAsync(request.OrderId, request.Percentage.Value, request.Amount.Value, request.Overrides, cancellationToken);
    }
}
