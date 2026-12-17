// <copyright file="OpenProductionOrderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Plm.WhereUsed;

/// <summary>An open production order of an affected item.</summary>
public sealed record OpenProductionOrderDto
{
    /// <summary>Gets the order.</summary>
    public Guid ProductionOrderId { get; init; }

    /// <summary>Gets the number.</summary>
    public string OrderNumber { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the item code.</summary>
    public string ItemCode { get; init; } = string.Empty;

    /// <summary>Gets the item name.</summary>
    public string ItemName { get; init; } = string.Empty;

    /// <summary>Gets the quantity to make.</summary>
    public decimal TargetQuantity { get; init; }

    /// <summary>Gets the quantity still to make.</summary>
    public decimal RemainingQuantity { get; init; }

    /// <summary>Gets the planned end.</summary>
    public DateOnly? PlannedEndDate { get; init; }
}
