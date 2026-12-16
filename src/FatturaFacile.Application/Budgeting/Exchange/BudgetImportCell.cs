// <copyright file="BudgetImportCell.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Budgeting.Lines;

namespace FatturaFacile.Application.Budgeting.Exchange;

/// <summary>A valid row of an import.</summary>
/// <param name="Key">The combination.</param>
/// <param name="Slot">The month or quarter.</param>
/// <param name="Amount">The amount.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitPrice">The unit price.</param>
/// <param name="Notes">The notes.</param>
public sealed record BudgetImportCell(BudgetLineKey Key, int Slot, decimal Amount, decimal? Quantity, decimal? UnitPrice, string? Notes);
