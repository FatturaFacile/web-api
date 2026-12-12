// <copyright file="ListTransferOrdersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Transfers;

/// <summary>
/// Handles <see cref="ListTransferOrdersQuery"/> (the legacy "TransferOrderController::index").
/// </summary>
/// <param name="orders">The transfer orders.</param>
/// <param name="builder">The builder of the order resources.</param>
/// <param name="gridQuery">The grid query executor.</param>
public sealed class ListTransferOrdersQueryHandler(IRepository<TransferOrder> orders, TransferOrderDtoBuilder builder, IGridQuery gridQuery)
    : IRequestHandler<ListTransferOrdersQuery, GridResult<TransferOrderDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<TransferOrderDto>> Handle(ListTransferOrdersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<TransferOrderDto>> HandleCoreAsync(ListTransferOrdersQuery request, CancellationToken cancellationToken)
    {
        var query = orders.Query();
        if (request.Status is { } status)
        {
            query = query.Where(o => o.Status == status);
        }

        if (request.WarehouseFilterRequested)
        {
            var warehouseId = request.WarehouseId ?? Guid.Empty;
            query = query.Where(o => o.SourceWarehouseId == warehouseId || o.DestinationWarehouseId == warehouseId);
        }

        var ordered = query.OrderByDescending(o => o.CreatedAt).ThenByDescending(o => o.Id);
        var page = await gridQuery.ExecuteAsync(ordered, TransferOrderListing.Columns, request.Grid, found => found, cancellationToken).ConfigureAwait(false);
        if (page.Page is not { } current)
        {
            return GridResult.FromValues<TransferOrderDto>(page.Values!);
        }

        var built = (await builder.BuildAsync(current.Items, cancellationToken).ConfigureAwait(false)).ToDictionary(d => d.Id);
        return page.Map(o => built[o.Id]);
    }
}
