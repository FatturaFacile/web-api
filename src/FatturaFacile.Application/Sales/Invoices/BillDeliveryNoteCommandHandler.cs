// <copyright file="BillDeliveryNoteCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Handles <see cref="BillDeliveryNoteCommand"/>.
/// </summary>
/// <param name="invoicer">The delivery note invoicer.</param>
public sealed class BillDeliveryNoteCommandHandler(DeliveryNoteInvoicer invoicer) : IRequestHandler<BillDeliveryNoteCommand, InvoiceDto>
{
    /// <inheritdoc />
    public Task<InvoiceDto> Handle(BillDeliveryNoteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return invoicer.InvoiceAsync(request.NoteId, request.Overrides, cancellationToken);
    }
}
