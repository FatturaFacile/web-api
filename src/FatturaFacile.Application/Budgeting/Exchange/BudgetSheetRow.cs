// <copyright file="BudgetSheetRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.Exchange;

/// <summary>A row of an uploaded sheet.</summary>
/// <param name="Number">The row of the file, the first being 1.</param>
/// <param name="Cells">The texts of the cells.</param>
public sealed record BudgetSheetRow(int Number, IReadOnlyList<string> Cells);
