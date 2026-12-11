// <copyright file="CreateGoodsReceiptCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.GoodsReceiving;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.GoodsReceiving.Receipts;

/// <summary>
/// Handles <see cref="CreateGoodsReceiptCommand"/> (Laravel "GoodsReceiptService::create"): reserves the gapless receipt number
/// of the arrival year, validates the payload against the purchase order and saves the draft.
/// </summary>
/// <param name="receipts">The receipts.</param>
/// <param name="sequence">The gapless document numbers.</param>
/// <param name="writer">The receipt writer.</param>
/// <param name="views">The view builder.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateGoodsReceiptCommandHandler(
    IRepository<GoodsReceivingReceipt> receipts,
    IDocumentSequence sequence,
    GoodsReceiptWriter writer,
    GoodsReceiptViewBuilder views,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateGoodsReceiptCommand, GoodsReceiptDto>
{
    /// <inheritdoc/>
    public Task<GoodsReceiptDto> Handle(CreateGoodsReceiptCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GoodsReceiptDto> HandleCoreAsync(CreateGoodsReceiptCommand command, CancellationToken cancellationToken)
    {
        var arrival = command.PhysicalArrivalDate.Value!.Value;
        var number = (await sequence.NextAsync(DocumentTypes.GoodsReceiving, arrival.Year, cancellationToken).ConfigureAwait(false)).Number;
        var receipt = new GoodsReceivingReceipt(number, command.PurchaseOrderId.Value!.Value, Guid.Empty);
        receipt.AssignTenant(tenants.TenantId);
        await writer.WriteAsync(receipt, command, cancellationToken).ConfigureAwait(false);
        await receipts.AddAsync(receipt, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await views.BuildAsync([receipt], withLines: true, cancellationToken).ConfigureAwait(false))[0];
    }
}
