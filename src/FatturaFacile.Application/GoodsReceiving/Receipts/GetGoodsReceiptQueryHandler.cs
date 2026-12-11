// <copyright file="GetGoodsReceiptQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.GoodsReceiving.Common;
using FatturaFacile.Domain.GoodsReceiving;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.GoodsReceiving.Receipts;

/// <summary>
/// Handles <see cref="GetGoodsReceiptQuery"/> (Laravel "GoodsReceiptService::find").
/// </summary>
/// <param name="receipts">The receipts.</param>
/// <param name="views">The view builder.</param>
public sealed class GetGoodsReceiptQueryHandler(IRepository<GoodsReceivingReceipt> receipts, GoodsReceiptViewBuilder views)
    : IRequestHandler<GetGoodsReceiptQuery, GoodsReceiptDto>
{
    /// <inheritdoc/>
    public Task<GoodsReceiptDto> Handle(GetGoodsReceiptQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GoodsReceiptDto> HandleCoreAsync(GetGoodsReceiptQuery request, CancellationToken cancellationToken)
    {
        var receipt = await receipts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw GoodsReceivingErrors.Receipt();
        return (await views.BuildAsync([receipt], withLines: true, cancellationToken).ConfigureAwait(false))[0];
    }
}
