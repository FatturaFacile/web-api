// <copyright file="MaterialIssueInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>A component to issue.</summary>
public sealed record MaterialIssueInput
{
    /// <summary>Gets the order line.</summary>
    public Optional<Guid?> LineId { get; init; }

    /// <summary>Gets the quantity.</summary>
    public Optional<decimal?> Quantity { get; init; }

    /// <summary>Gets the lot to take.</summary>
    public Optional<Guid?> LotId { get; init; }
}
