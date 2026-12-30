// <copyright file="DownloadDocumentPdfQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Portal;
using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Handles <see cref="DownloadDocumentPdfQuery"/>.</summary>
/// <param name="invoices">The invoices.</param>
/// <param name="quotes">The quotes.</param>
/// <param name="deliveryNotes">The delivery notes.</param>
/// <param name="invoicePrinter">The invoice printer.</param>
/// <param name="quotePrinter">The quote printer.</param>
/// <param name="deliveryNotePrinter">The delivery note printer.</param>
public sealed class DownloadDocumentPdfQueryHandler(
    IRepository<Invoice> invoices,
    IRepository<Quote> quotes,
    IRepository<DeliveryNote> deliveryNotes,
    PortalInvoicePdfRenderer invoicePrinter,
    PortalQuotePdfRenderer quotePrinter,
    PortalDeliveryNotePdfRenderer deliveryNotePrinter) : IRequestHandler<DownloadDocumentPdfQuery, PortalPdfFileDto>
{
    /// <inheritdoc/>
    public Task<PortalPdfFileDto> Handle(DownloadDocumentPdfQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Type, request.Id, cancellationToken);
    }

    private static T Single<T>(IReadOnlyList<T> found, string type, Guid id) =>
        found.Count > 0 ? found[0] : throw EntityNotFoundException.For(type, id);

    private async Task<PortalPdfFileDto> HandleCoreAsync(string type, Guid id, CancellationToken cancellationToken)
    {
        switch (type)
        {
            case DocumentTypes.Invoice:
                var invoice = await invoices.ListAsync(d => d.Id == id, cancellationToken).ConfigureAwait(false);
                return await invoicePrinter.RenderAsync(Single(invoice, type, id), cancellationToken).ConfigureAwait(false);
            case DocumentTypes.Quote:
                var quote = await quotes.ListAsync(d => d.Id == id, cancellationToken).ConfigureAwait(false);
                return await quotePrinter.RenderAsync(Single(quote, type, id), cancellationToken).ConfigureAwait(false);
            case DocumentTypes.DeliveryNote:
                var note = await deliveryNotes.ListAsync(d => d.Id == id, cancellationToken).ConfigureAwait(false);
                return await deliveryNotePrinter.RenderAsync(Single(note, type, id), cancellationToken).ConfigureAwait(false);
            default:
                throw EntityNotFoundException.For("Document", type);
        }
    }
}
