// <copyright file="ListLoadUnitsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// Handles <see cref="ListLoadUnitsQuery"/>.
/// </summary>
/// <param name="units">The load units.</param>
/// <param name="reader">The load unit presenter.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListLoadUnitsQueryHandler(IRepository<LoadUnit> units, LoadUnitReader reader, IGridQuery gridQuery)
    : IRequestHandler<ListLoadUnitsQuery, GridResult<LoadUnitDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<LoadUnitDto>> Handle(ListLoadUnitsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<LoadUnit> Narrow(IQueryable<LoadUnit> query, ListLoadUnitsQuery request)
    {
        if (Guid.TryParse(request.WarehouseId, out var warehouseId))
        {
            query = query.Where(u => u.WarehouseId == warehouseId);
        }

        if (Guid.TryParse(request.BinId, out var binId))
        {
            query = query.Where(u => u.BinId == binId);
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            var status = request.Status;
            query = query.Where(u => u.Status == status);
        }

        if (!string.IsNullOrEmpty(request.ContainerType))
        {
            var containerType = request.ContainerType;
            query = query.Where(u => u.ContainerType == containerType);
        }

        if (!string.IsNullOrEmpty(request.Search))
        {
            var term = request.Search.ToUpperInvariant();
            query = query.Where(u => u.Lpn.ToUpperInvariant().Contains(term) || (u.Sscc != null && u.Sscc.ToUpperInvariant().Contains(term)));
        }

        return query;
    }

    private async Task<GridResult<LoadUnitDto>> HandleCoreAsync(ListLoadUnitsQuery request, CancellationToken cancellationToken)
    {
        var source = Narrow(units.Query(), request).OrderByDescending(u => u.CreatedAt).ThenByDescending(u => u.Id);
        var result = await gridQuery.ExecuteAsync(source, LoadUnitGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<LoadUnitDto>(values);
        }

        var page = result.Page!;
        var items = await reader.PresentAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<LoadUnitDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
