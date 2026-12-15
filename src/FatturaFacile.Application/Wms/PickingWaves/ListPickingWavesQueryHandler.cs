// <copyright file="ListPickingWavesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.PickingWaves;

/// <summary>Handles <see cref="ListPickingWavesQuery"/>.</summary>
/// <param name="waves">The waves.</param>
/// <param name="reader">The reader.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListPickingWavesQueryHandler(IRepository<PickingWave> waves, PickingWaveReader reader, IGridQuery gridQuery)
    : IRequestHandler<ListPickingWavesQuery, GridResult<PickingWaveDto>>
{
    /// <inheritdoc />
    public Task<GridResult<PickingWaveDto>> Handle(ListPickingWavesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<PickingWave> Narrow(IQueryable<PickingWave> query, ListPickingWavesQuery request)
    {
        if (Guid.TryParse(request.WarehouseId, out var warehouseId))
        {
            query = query.Where(w => w.WarehouseId == warehouseId);
        }

        if (Guid.TryParse(request.AssignedUserId, out var userId))
        {
            query = query.Where(w => w.AssignedUserId == userId);
        }

        if (!string.IsNullOrEmpty(request.WaveStatus))
        {
            var status = request.WaveStatus;
            query = query.Where(w => w.Status == status);
        }

        if (!string.IsNullOrEmpty(request.Strategy))
        {
            var strategy = request.Strategy;
            query = query.Where(w => w.Strategy == strategy);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
#pragma warning disable CA1304, CA1311, CA1862, MA0011, S1449 // Translated to SQL LOWER, the case insensitive search of both engines.
            var term = request.Search.Trim().ToLower();
            query = query.Where(w => w.WaveNumber.ToLower().Contains(term));
#pragma warning restore CA1304, CA1311, CA1862, MA0011, S1449
        }

        return query;
    }

    private async Task<GridResult<PickingWaveDto>> HandleCoreAsync(ListPickingWavesQuery request, CancellationToken cancellationToken)
    {
        var source = Narrow(waves.Query(), request).OrderByDescending(w => w.CreatedAt).ThenByDescending(w => w.Id);
        var result = await gridQuery.ExecuteAsync(source, PickingWaveGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<PickingWaveDto>(values);
        }

        var page = result.Page!;
        var items = await reader.PresentAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<PickingWaveDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
