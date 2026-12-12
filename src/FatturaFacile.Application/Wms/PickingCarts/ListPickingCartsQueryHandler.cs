// <copyright file="ListPickingCartsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.PickingCarts;

/// <summary>
/// Handles <see cref="ListPickingCartsQuery"/>.
/// </summary>
/// <param name="carts">The carts.</param>
/// <param name="reader">The presenter.</param>
/// <param name="gridQuery">The grid executor.</param>
public sealed class ListPickingCartsQueryHandler(IRepository<PickingCart> carts, PickingCartReader reader, IGridQuery gridQuery)
    : IRequestHandler<ListPickingCartsQuery, GridResult<PickingCartDto>>
{
    /// <inheritdoc />
    public Task<GridResult<PickingCartDto>> Handle(ListPickingCartsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<PickingCart> Narrow(IQueryable<PickingCart> query, ListPickingCartsQuery request)
    {
        if (Guid.TryParse(request.WarehouseId, out var warehouseId))
        {
            query = query.Where(c => c.WarehouseId == warehouseId);
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            var status = request.Status;
            query = query.Where(c => c.Status == status);
        }

        if (!string.IsNullOrEmpty(request.Search))
        {
            var term = request.Search.ToUpperInvariant();
            query = query.Where(c => c.Code.ToUpperInvariant().Contains(term) || c.Barcode.ToUpperInvariant().Contains(term));
        }

        return query;
    }

    private async Task<GridResult<PickingCartDto>> HandleCoreAsync(ListPickingCartsQuery request, CancellationToken cancellationToken)
    {
        var source = Narrow(carts.Query(), request).OrderBy(c => c.Code).ThenBy(c => c.Id);
        var result = await gridQuery.ExecuteAsync(source, PickingCartGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<PickingCartDto>(values);
        }

        var page = result.Page!;
        var items = await reader.PresentAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<PickingCartDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
