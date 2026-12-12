// <copyright file="ListPackingStationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.PackingStations;

/// <summary>
/// Handles <see cref="ListPackingStationsQuery"/>.
/// </summary>
/// <param name="stations">The stations.</param>
/// <param name="reader">The presenter.</param>
/// <param name="gridQuery">The grid executor.</param>
public sealed class ListPackingStationsQueryHandler(IRepository<PackingStation> stations, PackingStationReader reader, IGridQuery gridQuery)
    : IRequestHandler<ListPackingStationsQuery, GridResult<PackingStationDto>>
{
    /// <inheritdoc />
    public Task<GridResult<PackingStationDto>> Handle(ListPackingStationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<PackingStation> Narrow(IQueryable<PackingStation> query, ListPackingStationsQuery request)
    {
        if (Guid.TryParse(request.WarehouseId, out var warehouseId))
        {
            query = query.Where(s => s.WarehouseId == warehouseId);
        }

        if (WmsRules.ReadBooleanFilter(request.IsActive) is { } active)
        {
            query = query.Where(s => s.IsActive == active);
        }

        if (!string.IsNullOrEmpty(request.Search))
        {
            var term = request.Search.ToUpperInvariant();
            query = query.Where(s => s.Code.ToUpperInvariant().Contains(term) || s.Name.ToUpperInvariant().Contains(term));
        }

        return query;
    }

    private async Task<GridResult<PackingStationDto>> HandleCoreAsync(ListPackingStationsQuery request, CancellationToken cancellationToken)
    {
        var source = Narrow(stations.Query(), request).OrderBy(s => s.Code).ThenBy(s => s.Id);
        var result = await gridQuery.ExecuteAsync(source, PackingStationGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<PackingStationDto>(values);
        }

        var page = result.Page!;
        var items = await reader.PresentAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<PackingStationDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
