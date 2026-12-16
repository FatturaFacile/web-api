// <copyright file="BudgetGridCellValues.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.Cells;

/// <summary>What is written into a column of the grid.</summary>
/// <param name="Amount">The amount.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitPrice">The unit price.</param>
/// <param name="Notes">The notes.</param>
public sealed record BudgetGridCellValues(decimal Amount, decimal? Quantity, decimal? UnitPrice, string? Notes);
