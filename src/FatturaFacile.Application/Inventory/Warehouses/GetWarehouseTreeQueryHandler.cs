// <copyright file="GetWarehouseTreeQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Bins;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// Handles <see cref="GetWarehouseTreeQuery"/>.
/// </summary>
/// <param name="warehouses">The warehouses.</param>
/// <param name="reader">The structure reader.</param>
/// <param name="capacity">The capacity service.</param>
public sealed class GetWarehouseTreeQueryHandler(IRepository<Warehouse> warehouses, WarehouseStructureReader reader, WarehouseCapacityService capacity)
    : IRequestHandler<GetWarehouseTreeQuery, IReadOnlyList<WarehouseTreeNodeDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<WarehouseTreeNodeDto>> Handle(GetWarehouseTreeQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static WarehouseTreeNodeDto ZoneNode(WarehouseZone zone, WarehouseStructure structure, Dictionary<Guid, BinDescriptionDto> described) =>
        new("zone", zone.Id, zone.Code)
        {
            Name = zone.Name,
            ZoneType = zone.ZoneType,
            Children = [.. structure.AislesOf(zone.Id).Select(aisle => AisleNode(zone, aisle, structure, described))],
        };

    private static WarehouseTreeNodeDto AisleNode(WarehouseZone zone, WarehouseAisle aisle, WarehouseStructure structure, Dictionary<Guid, BinDescriptionDto> described) =>
        new("aisle", aisle.Id, aisle.Code)
        {
            Children = [.. structure.RacksOf(aisle.Id).Select(rack => RackNode(zone, aisle, rack, structure, described))],
        };

    private static WarehouseTreeNodeDto RackNode(WarehouseZone zone, WarehouseAisle aisle, WarehouseRack rack, WarehouseStructure structure, Dictionary<Guid, BinDescriptionDto> described) =>
        new("rack", rack.Id, rack.Code)
        {
            Children = [.. structure.BinsOf(rack.Id).Select(bin => BinNode(zone, aisle, rack, bin, described))],
        };

    private static WarehouseTreeNodeDto BinNode(WarehouseZone zone, WarehouseAisle aisle, WarehouseRack rack, WarehouseBin bin, Dictionary<Guid, BinDescriptionDto> described)
    {
        var occupancy = described.GetValueOrDefault(bin.Id)?.Occupancy;
        return new WarehouseTreeNodeDto("bin", bin.Id, bin.Code)
        {
            BinType = bin.BinType,
            Barcode = bin.Barcode,
            FullPathCode = string.Join('-', zone.Code, aisle.Code, rack.Code, bin.Code),
            IsLocked = bin.IsLocked,
            BlockReason = bin.BlockReason,
            Occupancy = occupancy,
            WeightUtilizationPct = occupancy is null ? null : WarehouseUtilization.Percent(WarehouseUtilization.Parse(occupancy.WeightKg), bin.MaxWeightKg),
            VolumeUtilizationPct = occupancy is null ? null : WarehouseUtilization.Percent(WarehouseUtilization.Parse(occupancy.VolumeM3), bin.MaxVolumeCbm),
        };
    }

    private async Task<IReadOnlyList<WarehouseTreeNodeDto>> HandleCoreAsync(GetWarehouseTreeQuery request, CancellationToken cancellationToken)
    {
        _ = await warehouses.GetByIdAsync(request.WarehouseId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(Warehouse), request.WarehouseId);
        var structure = await reader.ReadAsync([request.WarehouseId], cancellationToken).ConfigureAwait(false);
        var described = (await capacity.DescribeAsync(structure.Bins, cancellationToken).ConfigureAwait(false)).ToDictionary(d => d.Id);
        return [.. structure.Zones.Select(zone => ZoneNode(zone, structure, described))];
    }
}
