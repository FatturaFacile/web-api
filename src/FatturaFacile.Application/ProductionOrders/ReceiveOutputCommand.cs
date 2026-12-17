// <copyright file="ReceiveOutputCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>Receives output of an order into stock.</summary>
public sealed record ReceiveOutputCommand : ICommand<MaterialMovementDto>, ITransactionalRequest
{
    /// <summary>Gets the order.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the quantity.</summary>
    public Optional<decimal?> Quantity { get; init; }

    /// <summary>Gets the lot number.</summary>
    public Optional<string?> LotNumber { get; init; }

    /// <summary>Gets a value indicating whether to number the lot after the order when none is given.</summary>
    public Optional<bool?> GenerateLot { get; init; }

    /// <summary>Gets the serial numbers, one per unit.</summary>
    public Optional<IReadOnlyList<string>?> SerialNumbers { get; init; }

    /// <summary>Gets the warehouse, the output one of the order by default.</summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>Gets the posting date, today by default.</summary>
    public Optional<DateOnly?> PostingDate { get; init; }
}
