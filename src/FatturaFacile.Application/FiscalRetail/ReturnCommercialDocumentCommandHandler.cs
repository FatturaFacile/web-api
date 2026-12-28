// <copyright file="ReturnCommercialDocumentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Handles <see cref="ReturnCommercialDocumentCommand"/>.</summary>
/// <param name="issuer">The issuer.</param>
/// <param name="documents">The documents.</param>
/// <param name="lines">The lines.</param>
/// <param name="transmitter">The transmitter.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReturnCommercialDocumentCommandHandler(
    CommercialDocumentIssuer issuer,
    IRepository<CommercialDocument> documents,
    IRepository<CommercialDocumentLine> lines,
    CorrispettiviTransmitter transmitter,
    CommercialDocumentPresenter presenter,
    IUnitOfWork unitOfWork) : IRequestHandler<ReturnCommercialDocumentCommand, CommercialDocumentDto>
{
    /// <inheritdoc/>
    public Task<CommercialDocumentDto> Handle(ReturnCommercialDocumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static CommercialDocumentLineDraft Part(CommercialDocumentLine sold, decimal quantity, IReadOnlyList<CommercialDocumentLine> returned)
    {
        var open = sold.Quantity - returned.Sum(r => r.Quantity);

        // The last part takes what is left, so the returns of a line add up to the cent.
        var net = quantity == open ? sold.NetAmount - returned.Sum(r => r.NetAmount) : Math.Round(sold.NetAmount * quantity / sold.Quantity, 2, MidpointRounding.AwayFromZero);
        var tax = quantity == open ? sold.TaxAmount - returned.Sum(r => r.TaxAmount) : Math.Round(sold.TaxAmount * quantity / sold.Quantity, 2, MidpointRounding.AwayFromZero);
        return new CommercialDocumentLineDraft(sold.Description, quantity, sold.UnitPrice, sold.TaxRate, sold.VatNature, net, tax) { SourceLineId = sold.Id };
    }

    private async Task<CommercialDocumentDto> HandleCoreAsync(ReturnCommercialDocumentCommand request, CancellationToken cancellationToken)
    {
        var id = await StoreAsync(request, cancellationToken).ConfigureAwait(false);
        await transmitter.TransmitDocumentAsync(id, cancellationToken).ConfigureAwait(false);
        return await presenter.GetAsync(id, cancellationToken).ConfigureAwait(false);
    }

    private async Task<Guid> StoreAsync(ReturnCommercialDocumentCommand request, CancellationToken cancellationToken)
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        _ = await issuer.LockTodayAsync(cancellationToken).ConfigureAwait(false);
        var (sale, sold) = await CommercialDocumentCorrections.SaleAsync(documents, lines, request.Id, cancellationToken).ConfigureAwait(false);
        if (await documents.AnyAsync(d => d.RelatedDocumentId == sale.Id && d.DocumentType == CommercialDocument.VoidType, cancellationToken).ConfigureAwait(false))
        {
            throw new BusinessRuleViolationException("commercial_document_already_corrected", "This document has already been corrected.");
        }

        var parts = await PartsAsync(request, sold, cancellationToken).ConfigureAwait(false);
        var document = await issuer.StageAsync(CommercialDocumentCorrections.Of(sale, CommercialDocument.ReturnType, parts), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        return document.Id;
    }

    private async Task<IReadOnlyList<CommercialDocumentLineDraft>> PartsAsync(ReturnCommercialDocumentCommand request, IReadOnlyList<CommercialDocumentLine> sold, CancellationToken cancellationToken)
    {
        var ids = sold.Select(l => (Guid?)l.Id).ToArray();
        var earlier = (await lines.ListAsync(l => ids.Contains(l.SourceLineId), cancellationToken).ConfigureAwait(false)).ToLookup(l => l.SourceLineId!.Value);
        var requested = (request.Lines ?? []).ToDictionary(l => l.LineId!.Value, l => l.Quantity!.Value);
        var everything = requested.Count == 0;
        var parts = new List<CommercialDocumentLineDraft>();
        foreach (var line in sold)
        {
            IReadOnlyList<CommercialDocumentLine> returned = [.. earlier[line.Id]];
            var open = line.Quantity - returned.Sum(r => r.Quantity);
            var asked = requested.Remove(line.Id, out var wanted);
            var named = asked ? Math.Round(wanted, 4, MidpointRounding.AwayFromZero) : 0m;
            var quantity = everything ? open : named;
            if (quantity <= 0m)
            {
                continue;
            }

            if (quantity > open)
            {
                throw new BusinessRuleViolationException("commercial_document_return_exceeds", "The quantity is above what is still open on the line.");
            }

            parts.Add(Part(line, quantity, returned));
        }

        return parts.Count == 0 || requested.Count > 0
            ? throw new BusinessRuleViolationException("commercial_document_return_empty", "There is nothing to return on these lines.")
            : parts;
    }
}
