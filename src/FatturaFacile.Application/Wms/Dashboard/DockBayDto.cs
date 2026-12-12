// <copyright file="DockBayDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Dashboard;

/// <summary>
/// A dock door with its state on the dashboard.
/// </summary>
/// <param name="DoorId">The door.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="WarehouseId">The warehouse.</param>
/// <param name="Direction">The direction the door serves.</param>
/// <param name="Status">"free", "occupied" or "blocked".</param>
/// <param name="Current">The truck at the door.</param>
/// <param name="Next">The next truck booked.</param>
public sealed record DockBayDto(Guid DoorId, string Code, string? Name, Guid WarehouseId, string Direction, string Status, DockBayOccupantDto? Current, DockBayOccupantDto? Next);
