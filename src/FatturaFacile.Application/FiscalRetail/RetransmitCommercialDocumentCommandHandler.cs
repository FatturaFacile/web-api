// <copyright file="RetransmitCommercialDocumentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Handles <see cref="RetransmitCommercialDocumentCommand"/>.</summary>
/// <param name="documents">The documents.</param>
/// <param name="transmitter">The transmitter.</param>
/// <param name="presenter">The presenter.</param>
public sealed class RetransmitCommercialDocumentCommandHandler(
    IRepository<CommercialDocument> documents,
    CorrispettiviTransmitter transmitter,
    CommercialDocumentPresenter presenter) : IRequestHandler<RetransmitCommercialDocumentCommand, CommercialDocumentDto>
{
    /// <inheritdoc/>
    public Task<CommercialDocumentDto> Handle(RetransmitCommercialDocumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CommercialDocumentDto> HandleCoreAsync(RetransmitCommercialDocumentCommand request, CancellationToken cancellationToken)
    {
        var document = await documents.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CommercialDocument), request.Id);
        if (!string.Equals(document.GatewayStatus, CorrispettiviGatewayStatuses.Failed, StringComparison.Ordinal))
        {
            throw new BusinessRuleViolationException("commercial_document_not_failed", "Only a document whose transmission failed can be sent again.");
        }

        await transmitter.TransmitDocumentAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await presenter.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
    }
}
