// <copyright file="CancelProductionOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>Cancels an order that moved nothing.</summary>
public sealed record CancelProductionOrderCommand : ICommand<ProductionOrderDto>, ITransactionalRequest
{
    /// <summary>Gets the order.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the reason.</summary>
    public Optional<string?> Reason { get; init; }
}
