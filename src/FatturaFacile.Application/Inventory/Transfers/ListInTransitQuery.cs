// <copyright file="ListInTransitQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Transfers;

/// <summary>
/// Lists the stock in transit between warehouses (the legacy "LocationTopologyController::inTransit").
/// </summary>
public sealed record ListInTransitQuery : IQuery<IReadOnlyList<InTransitLineDto>>
{
    /// <summary>
    /// Gets the destination warehouse to keep.
    /// </summary>
    public Optional<Guid?> DestinationWarehouseId { get; init; }
}
