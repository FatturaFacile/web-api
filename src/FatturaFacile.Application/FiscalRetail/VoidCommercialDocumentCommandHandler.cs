// <copyright file="VoidCommercialDocumentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Handles <see cref="VoidCommercialDocumentCommand"/>.</summary>
/// <param name="issuer">The issuer.</param>
/// <param name="documents">The documents.</param>
/// <param name="lines">The lines.</param>
/// <param name="transmitter">The transmitter.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class VoidCommercialDocumentCommandHandler(
    CommercialDocumentIssuer issuer,
    IRepository<CommercialDocument> documents,
    IRepository<CommercialDocumentLine> lines,
    CorrispettiviTransmitter transmitter,
    CommercialDocumentPresenter presenter,
    IUnitOfWork unitOfWork) : IRequestHandler<VoidCommercialDocumentCommand, CommercialDocumentDto>
{
    /// <inheritdoc/>
    public Task<CommercialDocumentDto> Handle(VoidCommercialDocumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CommercialDocumentDto> HandleCoreAsync(VoidCommercialDocumentCommand request, CancellationToken cancellationToken)
    {
        var id = await StoreAsync(request, cancellationToken).ConfigureAwait(false);
        await transmitter.TransmitDocumentAsync(id, cancellationToken).ConfigureAwait(false);
        return await presenter.GetAsync(id, cancellationToken).ConfigureAwait(false);
    }

    private async Task<Guid> StoreAsync(VoidCommercialDocumentCommand request, CancellationToken cancellationToken)
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        _ = await issuer.LockTodayAsync(cancellationToken).ConfigureAwait(false);
        var (sale, sold) = await CommercialDocumentCorrections.SaleAsync(documents, lines, request.Id, cancellationToken).ConfigureAwait(false);
        if (await documents.AnyAsync(d => d.RelatedDocumentId == sale.Id, cancellationToken).ConfigureAwait(false))
        {
            throw new BusinessRuleViolationException("commercial_document_already_corrected", "This document has already been corrected.");
        }

        var copied = sold.Select(l => new CommercialDocumentLineDraft(l.Description, l.Quantity, l.UnitPrice, l.TaxRate, l.VatNature, l.NetAmount, l.TaxAmount) { SourceLineId = l.Id });
        var document = await issuer.StageAsync(CommercialDocumentCorrections.Of(sale, CommercialDocument.VoidType, [.. copied]), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        return document.Id;
    }
}
