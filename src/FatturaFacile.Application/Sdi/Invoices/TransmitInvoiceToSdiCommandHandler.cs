// <copyright file="TransmitInvoiceToSdiCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Sdi.Documents;
using FatturaFacile.Application.Sdi.Xml;
using MediatR;

namespace FatturaFacile.Application.Sdi.Invoices;

/// <summary>
/// Handles <see cref="TransmitInvoiceToSdiCommand"/>. The transmitter owns its transactions.
/// </summary>
/// <param name="loader">Reads the invoice.</param>
/// <param name="transmitter">Sends it.</param>
/// <param name="mapper">The mapper.</param>
public sealed class TransmitInvoiceToSdiCommandHandler(FatturaPaSourceLoader loader, SdiInvoiceTransmitter transmitter, IMapper mapper)
    : IRequestHandler<TransmitInvoiceToSdiCommand, InvoiceSdiMetadataDto>
{
    /// <inheritdoc />
    public Task<InvoiceSdiMetadataDto> Handle(TransmitInvoiceToSdiCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InvoiceSdiMetadataDto> HandleCoreAsync(TransmitInvoiceToSdiCommand request, CancellationToken cancellationToken)
    {
        var source = await loader.LoadAsync(request.InvoiceId, cancellationToken).ConfigureAwait(false);
        var outcome = await transmitter.SendAsync(source, cancellationToken).ConfigureAwait(false);
        return mapper.Map<InvoiceSdiMetadataDto>(outcome.Metadata);
    }
}
