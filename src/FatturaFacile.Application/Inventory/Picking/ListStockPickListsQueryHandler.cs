// <copyright file="ListStockPickListsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Picking;

/// <summary>
/// Handles <see cref="ListStockPickListsQuery"/>.
/// </summary>
/// <param name="lists">The pick lists.</param>
/// <param name="dtos">The DTO builder.</param>
/// <param name="gridQuery">The grid query executor.</param>
public sealed class ListStockPickListsQueryHandler(IRepository<StockPickList> lists, StockPickListDtoBuilder dtos, IGridQuery gridQuery)
    : IRequestHandler<ListStockPickListsQuery, GridResult<StockPickListDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<StockPickListDto>> Handle(ListStockPickListsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<StockPickListDto>> HandleCoreAsync(ListStockPickListsQuery request, CancellationToken cancellationToken)
    {
        var query = lists.Query();
        if (request.WarehouseFilterRequested)
        {
            var warehouseId = request.WarehouseId ?? Guid.Empty;
            query = query.Where(l => l.WarehouseId == warehouseId);
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            var status = request.Status;
            query = query.Where(l => l.Status == status);
        }

        var ordered = query.OrderByDescending(l => l.CreatedAt).ThenBy(l => l.Id);
        var page = await gridQuery.ExecuteAsync(ordered, StockPickListListing.Columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        var built = page.Page is { } rowsOfPage
            ? await dtos.BuildAsync([.. rowsOfPage.Items], cancellationToken).ConfigureAwait(false)
            : [];
        var byId = built.ToDictionary(d => d.Id);
        return page.Map(l => byId[l.Id]);
    }
}
