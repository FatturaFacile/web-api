// <copyright file="GetWarehouseCapacitySummaryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Bins;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// Handles <see cref="GetWarehouseCapacitySummaryQuery"/>.
/// </summary>
/// <param name="warehouses">The warehouses.</param>
/// <param name="reader">The structure reader.</param>
/// <param name="capacity">The capacity service.</param>
public sealed class GetWarehouseCapacitySummaryQueryHandler(IRepository<Warehouse> warehouses, WarehouseStructureReader reader, WarehouseCapacityService capacity)
    : IRequestHandler<GetWarehouseCapacitySummaryQuery, IReadOnlyList<ZoneCapacityDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ZoneCapacityDto>> Handle(GetWarehouseCapacitySummaryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ZoneCapacityDto>> HandleCoreAsync(GetWarehouseCapacitySummaryQuery request, CancellationToken cancellationToken)
    {
        _ = await warehouses.GetByIdAsync(request.WarehouseId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(Warehouse), request.WarehouseId);
        var structure = await reader.ReadAsync([request.WarehouseId], cancellationToken).ConfigureAwait(false);
        var described = (await capacity.DescribeAsync(structure.Bins, cancellationToken).ConfigureAwait(false)).ToDictionary(d => d.Id);
        var summary = new List<ZoneCapacityDto>();
        foreach (var zone in structure.Zones)
        {
            var bins = structure.BinsOfZone(zone.Id);
            var weight = 0m;
            var volume = 0m;
            var occupied = 0;
            foreach (var bin in bins)
            {
                var held = described[bin.Id].Occupancy;
                weight += WarehouseUtilization.Parse(held.WeightKg);
                volume += WarehouseUtilization.Parse(held.VolumeM3);
                occupied += WarehouseUtilization.Parse(held.Quantity) > 0m ? 1 : 0;
            }

            var maxWeight = bins.Sum(b => b.MaxWeightKg ?? 0m);
            var maxVolume = bins.Sum(b => b.MaxVolumeCbm ?? 0m);
            summary.Add(new ZoneCapacityDto(
                zone.Id,
                zone.Code,
                bins.Count,
                bins.Count(b => b.IsLocked),
                occupied,
                weight,
                maxWeight,
                volume,
                maxVolume,
                WarehouseUtilization.Percent(weight, maxWeight),
                WarehouseUtilization.Percent(volume, maxVolume)));
        }

        return summary;
    }
}
