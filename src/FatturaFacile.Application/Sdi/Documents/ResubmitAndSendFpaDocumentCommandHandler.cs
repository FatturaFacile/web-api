// <copyright file="ResubmitAndSendFpaDocumentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Application.Sdi.Xml;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Sdi;
using MediatR;

namespace FatturaFacile.Application.Sdi.Documents;

/// <summary>
/// Handles <see cref="ResubmitAndSendFpaDocumentCommand"/>.
/// </summary>
/// <param name="documents">The envelopes.</param>
/// <param name="invoices">The sales invoices.</param>
/// <param name="loader">Reads the invoice.</param>
/// <param name="transmitter">Sends it.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ResubmitAndSendFpaDocumentCommandHandler(
    IRepository<FpaDocument> documents,
    IRepository<Invoice> invoices,
    FatturaPaSourceLoader loader,
    SdiInvoiceTransmitter transmitter,
    IDateTimeProvider clock,
    IMapper mapper)
    : IRequestHandler<ResubmitAndSendFpaDocumentCommand, FpaDocumentDto>
{
    /// <inheritdoc />
    public Task<FpaDocumentDto> Handle(ResubmitAndSendFpaDocumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FpaDocumentDto> HandleCoreAsync(ResubmitAndSendFpaDocumentCommand request, CancellationToken cancellationToken)
    {
        var rejected = await RejectedEnvelopeRule.LoadAsync(documents, request.Id, clock.UtcNow, cancellationToken).ConfigureAwait(false);
        if (rejected.InvoiceId is not { } invoiceId || !await invoices.AnyAsync(i => i.Id == invoiceId, cancellationToken).ConfigureAwait(false))
        {
            throw SdiErrors.Resubmission("The rejected document has no invoice to resubmit.");
        }

        var source = await loader.LoadAsync(invoiceId, cancellationToken).ConfigureAwait(false);
        var outcome = await transmitter.ResendAsync(rejected, source, cancellationToken).ConfigureAwait(false);
        return mapper.Map<FpaDocumentDto>(outcome.Envelope);
    }
}
