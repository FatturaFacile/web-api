// <copyright file="ListGoodsReceiptsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Handles <see cref="ListGoodsReceiptsQuery"/>: a page of receipts, each with its lines as the Laravel resource shows them.
/// </summary>
/// <param name="receipts">The goods receipts.</param>
/// <param name="reader">The receipt reader.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListGoodsReceiptsQueryHandler(IRepository<PurchaseReceipt> receipts, PurchaseReceiptReader reader, IGridQuery gridQuery)
    : IRequestHandler<ListGoodsReceiptsQuery, GridResult<PurchaseReceiptDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PurchaseReceiptDto>> Handle(ListGoodsReceiptsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PurchaseReceiptDto>> HandleCoreAsync(ListGoodsReceiptsQuery request, CancellationToken cancellationToken)
    {
        var query = receipts.Query();
        if (request.PurchaseOrderId is { } orderId)
        {
            query = query.Where(r => r.PurchaseOrderId == orderId);
        }

        var ordered = query.OrderByDescending(r => r.ReceivedDate).ThenBy(r => r.Id);
        var page = await gridQuery.ExecuteAsync(ordered, GoodsReceiptListing.Columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        var lines = page.Page is { } rowsOfPage
            ? await reader.LinesOfAsync([.. rowsOfPage.Items.Select(r => r.Id)], cancellationToken).ConfigureAwait(false)
            : new Dictionary<Guid, IReadOnlyList<PurchaseReceiptLine>>();
        return page.Map(r => FulfilmentPresenter.MapReceipt(r, lines.TryGetValue(r.Id, out var rowsOfReceipt) ? rowsOfReceipt : []));
    }
}
