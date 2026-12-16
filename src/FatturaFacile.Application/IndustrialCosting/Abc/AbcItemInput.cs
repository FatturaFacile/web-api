// <copyright file="AbcItemInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.IndustrialCosting.Abc;

/// <summary>A batch to cost.</summary>
public sealed record AbcItemInput
{
    /// <summary>Gets the quantity.</summary>
    public Optional<decimal?> Quantity { get; init; }

    /// <summary>Gets the selling price per unit.</summary>
    public Optional<decimal?> SellingPrice { get; init; }

    /// <summary>Gets the direct material.</summary>
    public Optional<decimal?> DirectMaterial { get; init; }

    /// <summary>Gets the direct labor.</summary>
    public Optional<decimal?> DirectLabor { get; init; }

    /// <summary>Gets the direct machine cost.</summary>
    public Optional<decimal?> DirectMachine { get; init; }

    /// <summary>Gets the idle capacity cost.</summary>
    public Optional<decimal?> SubActivityCost { get; init; }

    /// <summary>Gets the product.</summary>
    public Optional<Guid?> ProductId { get; init; }

    /// <summary>Gets the product family.</summary>
    public Optional<string?> ProductFamily { get; init; }

    /// <summary>Gets the customer.</summary>
    public Optional<Guid?> CustomerId { get; init; }

    /// <summary>Gets the lot.</summary>
    public Optional<string?> LotNumber { get; init; }

    /// <summary>Gets the production order.</summary>
    public Optional<Guid?> ProductionOrderId { get; init; }

    /// <summary>Gets the consumed driver volumes.</summary>
    public IReadOnlyList<AbcConsumptionInput> Consumption { get; init; } = [];
}
