// <copyright file="BudgetGridCellDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.Cells;

/// <summary>One cell of the grid.</summary>
/// <param name="Amount">The amount.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitPrice">The unit price.</param>
public sealed record BudgetGridCellDto(string Amount, string? Quantity, string? UnitPrice);
