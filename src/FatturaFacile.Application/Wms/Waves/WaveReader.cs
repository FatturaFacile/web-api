// <copyright file="WaveReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.Waves;

/// <summary>
/// Presents waves with the summary of their warehouse.
/// </summary>
/// <param name="warehouses">The warehouses.</param>
public sealed class WaveReader(IRepository<Warehouse> warehouses)
{
    /// <summary>Presents the waves.</summary>
    /// <param name="waves">The waves.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The waves, in the same order.</returns>
    public Task<IReadOnlyList<WaveDto>> PresentAsync(IReadOnlyList<WmsWave> waves, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(waves);
        return PresentCoreAsync(waves, cancellationToken);
    }

    private async Task<IReadOnlyList<WaveDto>> PresentCoreAsync(IReadOnlyList<WmsWave> waves, CancellationToken cancellationToken)
    {
        var ids = waves.Select(w => w.WarehouseId).Distinct().ToList();
        var rows = ids.Count == 0
            ? []
            : await warehouses.ListAsync(w => ids.Contains(w.Id), cancellationToken).ConfigureAwait(false);
        var byId = rows.ToDictionary(w => w.Id, w => new WmsRefDto(w.Id, w.Code, w.Name));
        return waves.Select(w => new WaveDto(
            w.Id,
            w.WarehouseId,
            w.WaveRuleId,
            w.Number,
            w.Status,
            w.TaskCount,
            w.ReleasedAt,
            w.CompletedAt,
            w.Notes,
            byId.GetValueOrDefault(w.WarehouseId),
            w.CreatedAt,
            w.UpdatedAt)).ToList();
    }
}
