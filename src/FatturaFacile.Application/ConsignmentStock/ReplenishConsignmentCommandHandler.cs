// <copyright file="ReplenishConsignmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.ConsignmentStock;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Handles <see cref="ReplenishConsignmentCommand"/>.
/// </summary>
/// <param name="agreements">The agreements.</param>
/// <param name="dispatcher">The dispatcher.</param>
/// <param name="documents">The documents.</param>
/// <param name="views">The views.</param>
/// <param name="texts">The texts.</param>
public sealed class ReplenishConsignmentCommandHandler(
    IRepository<ConsignmentAgreement> agreements,
    ConsignmentDispatcher dispatcher,
    ConsignmentDocumentGenerator documents,
    ConsignmentViews views,
    ConsignmentTexts texts)
    : IRequestHandler<ReplenishConsignmentCommand, ConsignmentReplenishResultDto>
{
    /// <inheritdoc/>
    public Task<ConsignmentReplenishResultDto> Handle(ReplenishConsignmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ConsignmentReplenishResultDto> HandleCoreAsync(ReplenishConsignmentCommand request, CancellationToken cancellationToken)
    {
        var agreement = await agreements.GetByIdAsync(request.AgreementId, cancellationToken).ConfigureAwait(false)
            ?? throw ConsignmentStockErrors.AgreementNotFound();
        if (!string.Equals(agreement.Status, ConsignmentVocabulary.Active, StringComparison.Ordinal))
        {
            throw ConsignmentViolations.Rule("AGREEMENT_NOT_ACTIVE");
        }

        if (ConsignmentRules.IsOutbound(agreement.Direction))
        {
            var input = new ConsignmentDispatchInput(request.Lines) { OriginWarehouseId = request.OriginWarehouseId };
            var result = await dispatcher.DispatchAsync(agreement, input, cancellationToken).ConfigureAwait(false);
            agreements.Update(agreement);
            return new ConsignmentReplenishResultDto(result.DeliveryNoteId, PurchaseOrderId: null);
        }

        var items = await views.ProductsAsync(request.Lines.Select(l => l.ProductId.GetValueOrDefault()), cancellationToken).ConfigureAwait(false);
        var lines = request.Lines.Select(l =>
        {
            var product = items.GetValueOrDefault(l.ProductId.GetValueOrDefault()) ?? throw ConsignmentStockErrors.UnknownReference("product_id");
            return new PurchaseOrderLineInput
            {
                Description = product.Name,
                QuantityOrdered = l.Quantity,
                UnitPrice = product.CostPrice,
                TaxRate = product.TaxRate,
                Uom = product.UnitMeasure,
            };
        }).ToList();
        var notes = await texts.TextAsync("DOC.PO_NOTE_REPLENISH", cancellationToken, ("agreement", agreement.AgreementNumber)).ConfigureAwait(false);
        var order = await documents.CreateOrderAsync(agreement.PartnerId, lines, notes, cancellationToken).ConfigureAwait(false);
        return new ConsignmentReplenishResultDto(DeliveryNoteId: null, order.Id);
    }
}
