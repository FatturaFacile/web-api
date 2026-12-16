// <copyright file="BudgetGridSlotDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.Cells;

/// <summary>One column of the grid: a month, or a quarter.</summary>
/// <param name="Slot">The number of the column.</param>
/// <param name="Label">The label.</param>
/// <param name="FromPeriod">The first period.</param>
/// <param name="ToPeriod">The last period.</param>
public sealed record BudgetGridSlotDto(int Slot, string Label, int FromPeriod, int ToPeriod);
