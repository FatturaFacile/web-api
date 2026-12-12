// <copyright file="ListCostLayersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// Handles <see cref="ListCostLayersQuery"/>: the layers oldest first, one page at a time.
/// </summary>
/// <param name="builder">The layer builder.</param>
public sealed class ListCostLayersQueryHandler(InventoryCostLayerBuilder builder)
    : IRequestHandler<ListCostLayersQuery, GridPagedResult<InventoryCostLayerDto>>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<InventoryCostLayerDto>> Handle(ListCostLayersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridPagedResult<InventoryCostLayerDto>> HandleCoreAsync(ListCostLayersQuery query, CancellationToken cancellationToken)
    {
        var layers = await builder.BuildAsync(query.ItemId.Value, query.WarehouseId.Value, query.LotId.Value, query.OpenOnly, cancellationToken).ConfigureAwait(false);
        var perPage = query.PerPage.Value ?? ListCostLayersQuery.DefaultPerPage;
        var page = query.Page.Value ?? 1;
        return new GridPagedResult<InventoryCostLayerDto>([.. layers.Skip((page - 1) * perPage).Take(perPage)], layers.Count, page, perPage);
    }
}
