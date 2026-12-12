// <copyright file="PickingCartReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PickingCarts;

/// <summary>
/// Presents picking carts with their warehouse and compartments.
/// </summary>
/// <param name="warehouses">The warehouses.</param>
/// <param name="slots">The compartments.</param>
public sealed class PickingCartReader(IRepository<Warehouse> warehouses, IRepository<PickingCartSlot> slots)
{
    /// <summary>
    /// Presents the carts.
    /// </summary>
    /// <param name="carts">The carts.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>One line per cart, in the order given.</returns>
    public Task<IReadOnlyList<PickingCartDto>> PresentAsync(IReadOnlyList<PickingCart> carts, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(carts);
        return PresentCoreAsync(carts, cancellationToken);
    }

    private static PickingCartDto ToDto(PickingCart c, WmsRefDto? warehouse, IReadOnlyList<PickingCartSlotDto> slots) =>
        new(c.Id, c.WarehouseId, c.Code, c.Barcode, c.SlotCount, c.Status, c.Notes, warehouse, slots, c.CreatedAt, c.UpdatedAt);

    private async Task<IReadOnlyList<PickingCartDto>> PresentCoreAsync(IReadOnlyList<PickingCart> carts, CancellationToken cancellationToken)
    {
        var warehouseIds = carts.Select(c => c.WarehouseId).Distinct().ToList();
        var cartIds = carts.Select(c => c.Id).ToList();
        var warehouseRows = warehouseIds.Count == 0
            ? []
            : await warehouses.ListAsync(w => warehouseIds.Contains(w.Id), cancellationToken).ConfigureAwait(false);
        var slotRows = cartIds.Count == 0
            ? []
            : await slots.ListAsync(s => cartIds.Contains(s.PickingCartId), cancellationToken).ConfigureAwait(false);
        var warehouseById = warehouseRows.ToDictionary(w => w.Id, w => new WmsRefDto(w.Id, w.Code, w.Name));
        var slotsByCart = slotRows
            .OrderBy(s => s.SlotNumber)
            .GroupBy(s => s.PickingCartId)
            .ToDictionary(g => g.Key, g => (IReadOnlyList<PickingCartSlotDto>)[.. g.Select(s => new PickingCartSlotDto(s.Id, s.SlotNumber, s.SlotCode, s.Barcode, s.CurrentWaveOrderId))]);
        return [.. carts.Select(c => ToDto(c, warehouseById.GetValueOrDefault(c.WarehouseId), slotsByCart.GetValueOrDefault(c.Id) ?? []))];
    }
}
