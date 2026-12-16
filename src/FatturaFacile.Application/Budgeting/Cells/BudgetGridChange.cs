// <copyright file="BudgetGridChange.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.Cells;

/// <summary>A month changed by a write of a column.</summary>
/// <param name="Period">The fiscal period.</param>
/// <param name="Before">The amount before, when a line existed.</param>
/// <param name="After">The amount written.</param>
public sealed record BudgetGridChange(int Period, decimal? Before, decimal After);
