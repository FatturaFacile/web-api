// <copyright file="AddRepairPartCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Repairs;

/// <summary>
/// Takes a spare part out of stock for a repair (the legacy "RepairOrderController::addPart").
/// </summary>
/// <param name="Id">The repair.</param>
public sealed record AddRepairPartCommand(Guid Id) : ICommand<RepairOrderLineDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the spare part (required).
    /// </summary>
    public Optional<Guid?> StockItemId { get; init; }

    /// <summary>
    /// Gets the quantity (required, above zero).
    /// </summary>
    public Optional<decimal?> Quantity { get; init; }

    /// <summary>
    /// Gets the bin the part comes out of (required).
    /// </summary>
    public Optional<Guid?> SourceBinId { get; init; }

    /// <summary>
    /// Gets the lot the part comes from.
    /// </summary>
    public Optional<Guid?> LotId { get; init; }
}
