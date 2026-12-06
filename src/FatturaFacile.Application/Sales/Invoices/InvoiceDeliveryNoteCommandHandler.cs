// <copyright file="InvoiceDeliveryNoteCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Handles <see cref="InvoiceDeliveryNoteCommand"/>.
/// </summary>
/// <param name="invoicer">The service that invoices a delivery note.</param>
public sealed class InvoiceDeliveryNoteCommandHandler(DeliveryNoteInvoicer invoicer) : IRequestHandler<InvoiceDeliveryNoteCommand, InvoiceDto>
{
    /// <inheritdoc/>
    public Task<InvoiceDto> Handle(InvoiceDeliveryNoteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return invoicer.InvoiceAsync(request.NoteId, cancellationToken);
    }
}
