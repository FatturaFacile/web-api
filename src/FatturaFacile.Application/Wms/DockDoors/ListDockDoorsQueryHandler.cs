// <copyright file="ListDockDoorsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.DockDoors;

/// <summary>
/// Handles <see cref="ListDockDoorsQuery"/>.
/// </summary>
/// <param name="doors">The dock doors.</param>
/// <param name="reader">The door presenter.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListDockDoorsQueryHandler(IRepository<DockDoor> doors, DockDoorReader reader, IGridQuery gridQuery)
    : IRequestHandler<ListDockDoorsQuery, GridResult<DockDoorDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<DockDoorDto>> Handle(ListDockDoorsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<DockDoor> Narrow(IQueryable<DockDoor> query, ListDockDoorsQuery request)
    {
        if (Guid.TryParse(request.WarehouseId, out var warehouseId))
        {
            query = query.Where(d => d.WarehouseId == warehouseId);
        }

        if (!string.IsNullOrEmpty(request.Direction))
        {
            var direction = request.Direction;
            query = query.Where(d => d.Direction == direction);
        }

        if (WmsRules.ReadBooleanFilter(request.IsActive) is { } active)
        {
            query = query.Where(d => d.IsActive == active);
        }

        if (!string.IsNullOrEmpty(request.Search))
        {
            var term = request.Search.ToUpperInvariant();
            query = query.Where(d => d.Code.ToUpperInvariant().Contains(term) || (d.Name != null && d.Name.ToUpperInvariant().Contains(term)));
        }

        return query;
    }

    private async Task<GridResult<DockDoorDto>> HandleCoreAsync(ListDockDoorsQuery request, CancellationToken cancellationToken)
    {
        var source = Narrow(doors.Query(), request).OrderBy(d => d.Code).ThenBy(d => d.Id);
        var result = await gridQuery.ExecuteAsync(source, DockDoorGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<DockDoorDto>(values);
        }

        var page = result.Page!;
        var items = await reader.PresentAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<DockDoorDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
