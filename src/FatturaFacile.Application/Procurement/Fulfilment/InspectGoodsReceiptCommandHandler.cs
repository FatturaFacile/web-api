// <copyright file="InspectGoodsReceiptCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Handles <see cref="InspectGoodsReceiptCommand"/>.
/// </summary>
/// <param name="reader">The receipt reader.</param>
/// <param name="inspector">The inspection recorder.</param>
/// <param name="stock">The stock bookings of the released goods.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class InspectGoodsReceiptCommandHandler(
    PurchaseReceiptReader reader,
    GoodsReceiptInspector inspector,
    ProcurementStockBooker stock,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork)
    : IRequestHandler<InspectGoodsReceiptCommand, PurchaseReceiptDto>
{
    /// <inheritdoc/>
    public Task<PurchaseReceiptDto> Handle(InspectGoodsReceiptCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PurchaseReceiptDto> HandleCoreAsync(InspectGoodsReceiptCommand request, CancellationToken cancellationToken)
    {
        var user = currentUser.UserId ?? throw new UnauthenticatedException();
        var receipt = await reader.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var lines = await inspector.InspectAsync(receipt, request.Input, user, cancellationToken).ConfigureAwait(false);
        var inspected = (request.Input.Results ?? []).Select(r => r.PurchaseReceiptLineId).ToHashSet();
        await stock.ReleaseAsync(receipt, [.. lines.Where(l => inspected.Contains(l.Id))], cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return FulfilmentPresenter.MapReceipt(receipt, PurchaseReceiptReader.Ordered(lines));
    }
}
