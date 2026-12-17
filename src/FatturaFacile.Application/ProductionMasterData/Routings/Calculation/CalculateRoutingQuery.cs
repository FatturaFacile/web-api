// <copyright file="CalculateRoutingQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.Routings.Calculation;

/// <summary>Simulates the lead time and standard cost of a lot.</summary>
public sealed record CalculateRoutingQuery : IQuery<RoutingCalculationDto>
{
    /// <summary>Gets the routing.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the lot, 1 when not sent.</summary>
    public Optional<decimal?> Quantity { get; init; }

    /// <summary>Gets whether transfer batches overlap, true when not sent.</summary>
    public Optional<bool?> IncludeOverlap { get; init; }

    /// <summary>Gets the start instant.</summary>
    public Optional<DateTime?> StartDatetime { get; init; }
}
