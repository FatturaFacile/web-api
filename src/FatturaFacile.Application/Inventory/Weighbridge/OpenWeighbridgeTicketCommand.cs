// <copyright file="OpenWeighbridgeTicketCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Weighbridge;

/// <summary>
/// Opens a weighing ticket with the first weighing of a vehicle.
/// </summary>
public sealed record OpenWeighbridgeTicketCommand : ICommand<WeighbridgeTicketDto>, ITransactionalRequest, IWeighbridgeWeighingBody
{
    /// <summary>Gets the vehicle card (required).</summary>
    public Optional<Guid?> WeighbridgeVehicleId { get; init; }

    /// <summary>Gets the direction, "inbound" or "outbound" (required).</summary>
    public Optional<string?> Direction { get; init; }

    /// <summary>Gets the customer or supplier (the owner of the vehicle when left out).</summary>
    public Optional<Guid?> ContactId { get; init; }

    /// <summary>Gets the item that is weighed.</summary>
    public Optional<Guid?> StockItemId { get; init; }

    /// <inheritdoc />
    public Optional<decimal?> WeightKg { get; init; }

    /// <inheritdoc />
    public Optional<Guid?> ReadingId { get; init; }
}
