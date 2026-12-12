// <copyright file="PackingStationReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PackingStations;

/// <summary>
/// Presents packing stations with their warehouse.
/// </summary>
/// <param name="warehouses">The warehouses.</param>
public sealed class PackingStationReader(IRepository<Warehouse> warehouses)
{
    /// <summary>
    /// Presents the stations.
    /// </summary>
    /// <param name="stations">The stations.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>One line per station, in the order given.</returns>
    public Task<IReadOnlyList<PackingStationDto>> PresentAsync(IReadOnlyList<PackingStation> stations, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(stations);
        return PresentCoreAsync(stations, cancellationToken);
    }

    private static PackingStationDto ToDto(PackingStation s, WmsRefDto? warehouse) =>
        new(s.Id, s.WarehouseId, s.Code, s.Name, s.ScaleMode, s.ScaleEndpoint, s.LastScaleWeightKg, s.LastScaleAt, s.LabelPrinterName, s.DocPrinterName, s.IsActive, warehouse, s.CreatedAt, s.UpdatedAt);

    private async Task<IReadOnlyList<PackingStationDto>> PresentCoreAsync(IReadOnlyList<PackingStation> stations, CancellationToken cancellationToken)
    {
        var ids = stations.Select(s => s.WarehouseId).Distinct().ToList();
        var rows = ids.Count == 0
            ? []
            : await warehouses.ListAsync(w => ids.Contains(w.Id), cancellationToken).ConfigureAwait(false);
        var byId = rows.ToDictionary(w => w.Id, w => new WmsRefDto(w.Id, w.Code, w.Name));
        return [.. stations.Select(s => ToDto(s, byId.GetValueOrDefault(s.WarehouseId)))];
    }
}
