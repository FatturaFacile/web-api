// <copyright file="IssueDeferredInvoiceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Handles <see cref="IssueDeferredInvoiceCommand"/>.
/// </summary>
/// <param name="invoicer">The deferred invoicer.</param>
public sealed class IssueDeferredInvoiceCommandHandler(DeferredInvoicer invoicer) : IRequestHandler<IssueDeferredInvoiceCommand, InvoiceDto>
{
    /// <inheritdoc />
    public Task<InvoiceDto> Handle(IssueDeferredInvoiceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var ids = request.DeliveryNoteIds.Value!.Select(Guid.Parse).ToList();
        return invoicer.IssueAsync(ids, request.Overrides, cancellationToken);
    }
}
