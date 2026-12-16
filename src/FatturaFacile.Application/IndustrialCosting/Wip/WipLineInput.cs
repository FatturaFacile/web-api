// <copyright file="WipLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.IndustrialCosting.Wip;

/// <summary>An item to value; the costs are per completed unit.</summary>
public sealed record WipLineInput
{
    /// <summary>Gets the kind of item.</summary>
    public Optional<string?> ItemType { get; init; }

    /// <summary>Gets the quantity.</summary>
    public Optional<decimal?> Quantity { get; init; }

    /// <summary>Gets the degree of completion.</summary>
    public Optional<decimal?> CompletionPercentage { get; init; }

    /// <summary>Gets the direct cost per unit.</summary>
    public Optional<decimal?> DirectCostUnit { get; init; }

    /// <summary>Gets the fixed overhead per unit.</summary>
    public Optional<decimal?> FixedOverheadUnit { get; init; }

    /// <summary>Gets the variable overhead per unit.</summary>
    public Optional<decimal?> VariableOverheadUnit { get; init; }

    /// <summary>Gets the actual over normal capacity.</summary>
    public Optional<decimal?> CapacityUtilization { get; init; }

    /// <summary>Gets the administrative and commercial cost per unit.</summary>
    public Optional<decimal?> AdminCommercialUnit { get; init; }

    /// <summary>Gets the product.</summary>
    public Optional<Guid?> ProductId { get; init; }

    /// <summary>Gets the label.</summary>
    public Optional<string?> ProductLabel { get; init; }

    /// <summary>Gets the warehouse.</summary>
    public Optional<Guid?> WarehouseId { get; init; }
}
