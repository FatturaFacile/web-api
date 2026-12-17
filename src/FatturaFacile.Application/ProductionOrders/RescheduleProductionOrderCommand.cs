// <copyright file="RescheduleProductionOrderCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>Moves the planned dates of an order not yet started.</summary>
public sealed record RescheduleProductionOrderCommand : ICommand<ProductionOrderDto>, ITransactionalRequest
{
    /// <summary>Gets the order.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the new start.</summary>
    public Optional<DateOnly?> PlannedStartDate { get; init; }

    /// <summary>Gets the new end.</summary>
    public Optional<DateOnly?> PlannedEndDate { get; init; }

    /// <summary>Gets a value indicating whether to skip the capacity check.</summary>
    public Optional<bool?> AllowOverload { get; init; }
}
