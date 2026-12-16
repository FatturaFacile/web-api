// <copyright file="BudgetLineValues.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.Lines;

/// <summary>What is written on a budget line.</summary>
/// <param name="Amount">The amount.</param>
/// <param name="Source">Where it comes from.</param>
public sealed record BudgetLineValues(decimal Amount, string Source)
{
    /// <summary>Gets the driver that wrote the line.</summary>
    public Guid? DriverId { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the quantity behind the amount.</summary>
    public decimal? Quantity { get; init; }

    /// <summary>Gets the unit price behind the amount.</summary>
    public decimal? UnitPrice { get; init; }
}
