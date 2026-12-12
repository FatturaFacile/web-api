// <copyright file="PickingCartDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;

namespace FatturaFacile.Application.Wms.PickingCarts;

/// <summary>
/// A picking cart with its compartments (Laravel "PickingCartResource").
/// </summary>
/// <param name="Id">The cart.</param>
/// <param name="WarehouseId">The warehouse the cart belongs to.</param>
/// <param name="Code">The code.</param>
/// <param name="Barcode">The barcode.</param>
/// <param name="SlotCount">The number of compartments.</param>
/// <param name="Status">The status: "available", "in_use" or "maintenance".</param>
/// <param name="Notes">The notes.</param>
/// <param name="Warehouse">The warehouse in brief.</param>
/// <param name="Slots">The compartments, in order.</param>
/// <param name="CreatedAt">When the cart was created.</param>
/// <param name="UpdatedAt">When the cart was last changed.</param>
public sealed record PickingCartDto(Guid Id, Guid WarehouseId, string Code, string Barcode, int SlotCount, string Status, string? Notes, WmsRefDto? Warehouse, IReadOnlyList<PickingCartSlotDto> Slots, DateTime? CreatedAt, DateTime? UpdatedAt);
