// <copyright file="IssueCommercialDocumentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.PointOfSale;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Handles <see cref="IssueCommercialDocumentCommand"/>.</summary>
/// <param name="issuer">The issuer.</param>
/// <param name="documents">The documents.</param>
/// <param name="orders">The till sales.</param>
/// <param name="orderLines">The sale lines.</param>
/// <param name="payments">The payments.</param>
/// <param name="transmitter">The transmitter.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="sequence">The sequence that serialises the changes of a sale.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class IssueCommercialDocumentCommandHandler(
    CommercialDocumentIssuer issuer,
    IRepository<CommercialDocument> documents,
    IRepository<PosOrder> orders,
    IRepository<PosOrderLine> orderLines,
    IRepository<PosPaymentLine> payments,
    CorrispettiviTransmitter transmitter,
    CommercialDocumentPresenter presenter,
    IDocumentSequence sequence,
    IUnitOfWork unitOfWork) : IRequestHandler<IssueCommercialDocumentCommand, CommercialDocumentDto>
{
    /// <inheritdoc/>
    public Task<CommercialDocumentDto> Handle(IssueCommercialDocumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CommercialDocumentDto> HandleCoreAsync(IssueCommercialDocumentCommand request, CancellationToken cancellationToken)
    {
        var (id, created) = await StoreAsync(request, cancellationToken).ConfigureAwait(false);
        if (created)
        {
            await transmitter.TransmitDocumentAsync(id, cancellationToken).ConfigureAwait(false);
        }

        return await presenter.GetAsync(id, cancellationToken).ConfigureAwait(false);
    }

    private async Task<(Guid Id, bool Created)> StoreAsync(IssueCommercialDocumentCommand request, CancellationToken cancellationToken)
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        _ = await issuer.LockTodayAsync(cancellationToken).ConfigureAwait(false);
        CommercialDocumentDraft draft;
        if (request.PosSaleId is { } saleId)
        {
            // The lock of the invoice of a sale: a sale cannot get both at once.
            _ = await sequence.NextAsync(RetailReturnService.SaleLock, 0, cancellationToken).ConfigureAwait(false);

            // A sale gets one document: asking again returns it.
            var issued = await documents.ListAsync(d => d.PosSaleId == saleId && d.DocumentType == CommercialDocument.SaleType, cancellationToken).ConfigureAwait(false);
            if (issued.Count > 0)
            {
                return (issued[0].Id, false);
            }

            draft = await FromSaleAsync(saleId, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            var priced = request.Lines!.Select(l => CommercialDocumentLineDraft.Price(l.Description!, l.Quantity!.Value, l.UnitPrice!.Value, l.TaxRate!.Value, l.VatNature));
            draft = new CommercialDocumentDraft(CommercialDocument.SaleType, [.. priced]) { PaymentMethod = request.PaymentMethod };
        }

        var document = await issuer.StageAsync(draft, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        return (document.Id, true);
    }

    private async Task<CommercialDocumentDraft> FromSaleAsync(Guid saleId, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(saleId, cancellationToken).ConfigureAwait(false)
            ?? throw new FieldRuleViolationException("pos_reference_not_found", "pos_sale_id", "The selected record does not exist.");
        if (!PosOrderStatuses.IsSettled(order.Status) || order.LinkedInvoiceId is not null)
        {
            throw new FieldRuleViolationException("commercial_document_sale_not_eligible", "pos_sale_id", "Only a completed sale without an invoice can get a commercial document.");
        }

        var sold = await orderLines.ListAsync(l => l.PosOrderId == saleId, cancellationToken).ConfigureAwait(false);
        var tenders = await payments.ListAsync(p => p.PosOrderId == saleId, cancellationToken).ConfigureAwait(false);
        return new CommercialDocumentDraft(CommercialDocument.SaleType, [.. sold.OrderBy(l => l.Position).Select(CommercialDocumentLineDraft.From)])
        {
            PosSaleId = saleId,
            CustomerId = order.CustomerId,
            PaymentMethod = PosPaymentCodes.Of(tenders.Select(t => (t.TenderType, t.Amount))),
        };
    }
}
