// <copyright file="OpenRepairOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Repairs;

/// <summary>
/// Opens a repair of a serial number (the legacy "RepairOrderController::store"): the customer and the purchase value are copied
/// from the serial number, and so is whether the warranty covers the day.
/// </summary>
public sealed record OpenRepairOrderCommand : ICommand<RepairOrderDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the serial number that is repaired (required).
    /// </summary>
    public Optional<Guid?> StockSerialNumberId { get; init; }

    /// <summary>
    /// Gets the customer; the customer of the serial number when missing.
    /// </summary>
    public Optional<Guid?> ContactId { get; init; }

    /// <summary>
    /// Gets the fault the customer reports (required).
    /// </summary>
    public Optional<string?> FaultDescription { get; init; }
}
