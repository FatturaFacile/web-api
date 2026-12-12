// <copyright file="UpdateWarehouseZoneCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// Renames a zone or changes its type (the legacy "WarehouseStructureController::updateZone"). Turning a zone into quarantine or
/// transit takes its stock out of reservations and picking at once, because those read the zone type of the bin.
/// </summary>
/// <param name="Id">The zone.</param>
public sealed record UpdateWarehouseZoneCommand(Guid Id) : ICommand<WarehouseZoneDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the new name (at most 100 characters).
    /// </summary>
    public Optional<string?> Name { get; init; }

    /// <summary>
    /// Gets the new zone type.
    /// </summary>
    public Optional<string?> ZoneType { get; init; }
}
