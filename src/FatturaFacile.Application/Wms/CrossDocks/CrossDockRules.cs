// <copyright file="CrossDockRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.CrossDocks;

/// <summary>
/// The business rules of a cross-dock order (Laravel "CrossDockService"): doors of the warehouse used in their direction, one line
/// per item and an outbound quantity within the inbound one.
/// </summary>
/// <param name="doors">The dock doors.</param>
public sealed class CrossDockRules(IRepository<DockDoor> doors)
{
    /// <summary>Builds the lines of an order, one per item.</summary>
    /// <param name="orderId">The order.</param>
    /// <param name="input">The lines sent.</param>
    /// <returns>The new lines.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">An item is listed twice or more leaves than arrives.</exception>
    public static IReadOnlyList<CrossDockLine> BuildLines(Guid orderId, IReadOnlyList<CrossDockLineInput> input)
    {
        ArgumentNullException.ThrowIfNull(input);
        var seen = new HashSet<Guid>();
        var rows = new List<CrossDockLine>(input.Count);
        for (var index = 0; index < input.Count; index++)
        {
            var itemId = input[index].StockItemId.Value!.Value;
            var inbound = InventoryMath.Quantity(input[index].InboundQuantity.Value!.Value);
            var outbound = InventoryMath.Quantity(input[index].OutboundQuantity.Value ?? 0m);
            var prefix = string.Create(System.Globalization.CultureInfo.InvariantCulture, $"lines.{index}.");
            if (!seen.Add(itemId))
            {
                throw CrossDockErrors.DuplicateItem(prefix + "stock_item_id");
            }

            if (outbound > inbound)
            {
                throw CrossDockErrors.OutboundOverInbound(prefix + "outbound_quantity", inbound);
            }

            rows.Add(new CrossDockLine(orderId, itemId, inbound, outbound));
        }

        return rows;
    }

    /// <summary>Checks that the doors belong to the warehouse and serve the direction they are used for.</summary>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="inboundDoorId">The inbound door.</param>
    /// <param name="outboundDoorId">The outbound door.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task EnsureDoorsAsync(Guid warehouseId, Guid? inboundDoorId, Guid? outboundDoorId, CancellationToken cancellationToken)
    {
        await EnsureDoorAsync(warehouseId, inboundDoorId, "inbound_door_id", WmsDockDirections.Inbound, cancellationToken).ConfigureAwait(false);
        await EnsureDoorAsync(warehouseId, outboundDoorId, "outbound_door_id", WmsDockDirections.Outbound, cancellationToken).ConfigureAwait(false);
    }

    private async Task EnsureDoorAsync(Guid warehouseId, Guid? doorId, string field, string direction, CancellationToken cancellationToken)
    {
        if (doorId is not { } id)
        {
            return;
        }

        var door = await doors.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        if (door is null || door.WarehouseId != warehouseId)
        {
            throw CrossDockErrors.DoorOtherWarehouse(field);
        }

        if (!string.Equals(door.Direction, direction, StringComparison.Ordinal) && !string.Equals(door.Direction, WmsDockDirections.Both, StringComparison.Ordinal))
        {
            throw CrossDockErrors.DoorDirection(field, direction);
        }
    }
}
