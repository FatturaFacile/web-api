// <copyright file="CloseProductionOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>Closes a completed order and settles its variances.</summary>
public sealed record CloseProductionOrderCommand : ICommand<ProductionOrderDto>, ITransactionalRequest
{
    /// <summary>Gets the order.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the posting date, today by default.</summary>
    public Optional<DateOnly?> PostingDate { get; init; }
}
