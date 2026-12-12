// <copyright file="ListWavesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.Waves;

/// <summary>
/// Handles <see cref="ListWavesQuery"/>.
/// </summary>
/// <param name="waves">The waves.</param>
/// <param name="reader">The wave presenter.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListWavesQueryHandler(IRepository<WmsWave> waves, WaveReader reader, IGridQuery gridQuery)
    : IRequestHandler<ListWavesQuery, GridResult<WaveDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<WaveDto>> Handle(ListWavesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<WmsWave> Narrow(IQueryable<WmsWave> query, ListWavesQuery request)
    {
        if (Guid.TryParse(request.WarehouseId, out var warehouseId))
        {
            query = query.Where(w => w.WarehouseId == warehouseId);
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            var status = request.Status;
            query = query.Where(w => w.Status == status);
        }

        return query;
    }

    private async Task<GridResult<WaveDto>> HandleCoreAsync(ListWavesQuery request, CancellationToken cancellationToken)
    {
        var source = Narrow(waves.Query(), request).OrderByDescending(w => w.CreatedAt).ThenByDescending(w => w.Id);
        var result = await gridQuery.ExecuteAsync(source, WaveGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<WaveDto>(values);
        }

        var page = result.Page!;
        var items = await reader.PresentAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<WaveDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
