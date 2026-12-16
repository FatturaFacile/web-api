// <copyright file="BudgetGridSavedDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.Cells;

/// <summary>The outcome of saving cells.</summary>
/// <param name="Saved">The number of cells saved.</param>
public sealed record BudgetGridSavedDto(int Saved);
