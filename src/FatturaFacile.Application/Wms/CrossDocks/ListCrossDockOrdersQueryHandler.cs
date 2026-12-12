// <copyright file="ListCrossDockOrdersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.CrossDocks;

/// <summary>
/// Handles <see cref="ListCrossDockOrdersQuery"/>.
/// </summary>
/// <param name="orders">The orders.</param>
/// <param name="reader">The presenter.</param>
/// <param name="gridQuery">The grid execution.</param>
public sealed class ListCrossDockOrdersQueryHandler(IRepository<CrossDockOrder> orders, CrossDockReader reader, IGridQuery gridQuery)
    : IRequestHandler<ListCrossDockOrdersQuery, GridResult<CrossDockOrderDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CrossDockOrderDto>> Handle(ListCrossDockOrdersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<CrossDockOrder> Narrow(IQueryable<CrossDockOrder> query, ListCrossDockOrdersQuery request)
    {
        if (Guid.TryParse(request.WarehouseId, out var warehouseId))
        {
            query = query.Where(o => o.WarehouseId == warehouseId);
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            var status = request.Status;
            query = query.Where(o => o.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
#pragma warning disable CA1304, CA1311, CA1862, MA0011, S1449 // Translated to SQL LOWER, the case insensitive search of both engines.
            var term = request.Search.Trim().ToLower();
            query = query.Where(o => o.Number.ToLower().Contains(term) || o.InboundReference.ToLower().Contains(term) || o.OutboundReference.ToLower().Contains(term));
#pragma warning restore CA1304, CA1311, CA1862, MA0011, S1449
        }

        return query;
    }

    private async Task<GridResult<CrossDockOrderDto>> HandleCoreAsync(ListCrossDockOrdersQuery request, CancellationToken cancellationToken)
    {
        var source = Narrow(orders.Query(), request).OrderByDescending(o => o.CreatedAt).ThenByDescending(o => o.Id);
        var result = await gridQuery.ExecuteAsync(source, CrossDockGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<CrossDockOrderDto>(values);
        }

        var page = result.Page!;
        var rows = await reader.PresentAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<CrossDockOrderDto>(rows, page.Total, page.CurrentPage, page.PerPage));
    }
}
