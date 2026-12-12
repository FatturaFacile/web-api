// <copyright file="WarehouseDetailBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// Builds <see cref="WarehouseDetailDto"/> values with their zones.
/// </summary>
/// <param name="reader">The structure reader.</param>
public sealed class WarehouseDetailBuilder(WarehouseStructureReader reader)
{
    /// <summary>
    /// Builds the DTOs of some warehouses, in the order given.
    /// </summary>
    /// <param name="warehouses">The warehouses.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DTOs.</returns>
    public Task<IReadOnlyList<WarehouseDetailDto>> BuildAsync(IReadOnlyList<Warehouse> warehouses, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(warehouses);
        return BuildCoreAsync(warehouses, cancellationToken);
    }

    /// <summary>
    /// Builds the DTO of one warehouse.
    /// </summary>
    /// <param name="warehouse">The warehouse.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DTO.</returns>
    public async Task<WarehouseDetailDto> BuildOneAsync(Warehouse warehouse, CancellationToken cancellationToken) =>
        (await BuildAsync([warehouse], cancellationToken).ConfigureAwait(false))[0];

    private static WarehouseZoneDto ZoneOf(WarehouseZone zone, WarehouseStructure structure) =>
        new(zone.Id, zone.WarehouseId, zone.Code, zone.Name, zone.ZoneType, structure.BinsOfZone(zone.Id).Count);

    private async Task<IReadOnlyList<WarehouseDetailDto>> BuildCoreAsync(IReadOnlyList<Warehouse> warehouses, CancellationToken cancellationToken)
    {
        var structure = await reader.ReadAsync([.. warehouses.Select(w => w.Id)], cancellationToken).ConfigureAwait(false);
        return
        [
            .. warehouses.Select(w => new WarehouseDetailDto(
                w.Id,
                w.Code,
                w.Name,
                w.WarehouseType,
                w.PickingStrategy,
                w.IsVirtual,
                w.OwnerContactId,
                w.Address,
                w.City,
                w.PostalCode,
                w.Country,
                w.IsActive,
                w.AssignedUserId,
                w.IsPrimary,
                w.WarehouseType,
                w.LegalOwnerType,
                [.. structure.Zones.Where(z => z.WarehouseId == w.Id).Select(z => ZoneOf(z, structure))],
                w.CreatedAt,
                w.UpdatedAt)),
        ];
    }
}
