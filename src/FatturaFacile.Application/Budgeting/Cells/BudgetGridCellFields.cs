// <copyright file="BudgetGridCellFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.Cells;

/// <summary>One cell sent to the grid.</summary>
public sealed record BudgetGridCellFields
{
    /// <summary>Gets the account.</summary>
    public Optional<Guid?> AccountId { get; init; }

    /// <summary>Gets the cost center.</summary>
    public Optional<Guid?> CostCenterId { get; init; }

    /// <summary>Gets the project.</summary>
    public Optional<Guid?> ProjectId { get; init; }

    /// <summary>Gets the column: a month, or a quarter.</summary>
    public Optional<int?> Slot { get; init; }

    /// <summary>Gets the amount.</summary>
    public Optional<decimal?> Amount { get; init; }

    /// <summary>Gets the quantity.</summary>
    public Optional<decimal?> Quantity { get; init; }

    /// <summary>Gets the unit price.</summary>
    public Optional<decimal?> UnitPrice { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
