// <copyright file="ListPickWavesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Waves;

/// <summary>
/// Handles <see cref="ListPickWavesQuery"/> (the legacy "OutboundController::waves").
/// </summary>
/// <param name="waves">The waves.</param>
/// <param name="reader">The DTO builder.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListPickWavesQueryHandler(IRepository<PickWave> waves, PickWaveReader reader, IGridQuery gridQuery)
    : IRequestHandler<ListPickWavesQuery, GridResult<PickWaveDto>>
{
    private static readonly GridColumnMap<PickWave> Columns = new GridColumnMap<PickWave>()
        .Add("id", w => w.Id)
        .Add("wave_number", w => w.WaveNumber)
        .Add("warehouse_id", w => w.WarehouseId)
        .Add("status", w => w.Status)
        .Add("released_at", w => w.ReleasedAt)
        .Add("created_at", w => w.CreatedAt);

    /// <inheritdoc />
    public Task<GridResult<PickWaveDto>> Handle(ListPickWavesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PickWaveDto>> HandleCoreAsync(ListPickWavesQuery request, CancellationToken cancellationToken)
    {
        var query = waves.Query();
        if (Guid.TryParse(request.WarehouseId, out var warehouseId))
        {
            query = query.Where(w => w.WarehouseId == warehouseId);
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            var status = request.Status;
            query = query.Where(w => w.Status == status);
        }

        var page = await gridQuery.ExecuteAsync(query.OrderByDescending(w => w.CreatedAt).ThenBy(w => w.Id), Columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        var rowsOfPage = page.Page is { } p ? p.Items : [];
        var presented = (await reader.PresentAsync([.. rowsOfPage], withLists: false, cancellationToken).ConfigureAwait(false)).ToDictionary(d => d.Id);
        return page.Map(w => presented[w.Id]);
    }
}
