// <copyright file="DockDoorDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;

namespace FatturaFacile.Application.Wms.DockDoors;

/// <summary>
/// A dock door (Laravel "DockDoorResource").
/// </summary>
/// <param name="Id">The door.</param>
/// <param name="WarehouseId">The warehouse.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="Direction">The direction ("inbound", "outbound" or "both").</param>
/// <param name="IsActive">Whether the door is usable.</param>
/// <param name="Notes">The notes.</param>
/// <param name="Warehouse">The warehouse summary.</param>
/// <param name="CreatedAt">When the door was created.</param>
/// <param name="UpdatedAt">When the door was last changed.</param>
public sealed record DockDoorDto(Guid Id, Guid WarehouseId, string Code, string? Name, string Direction, bool IsActive, string? Notes, WmsRefDto? Warehouse, DateTime? CreatedAt, DateTime? UpdatedAt);
