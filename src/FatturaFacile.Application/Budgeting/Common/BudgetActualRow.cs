// <copyright file="BudgetActualRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Budgeting.Lines;

namespace FatturaFacile.Application.Budgeting.Common;

/// <summary>The posted actuals of one combination in one calendar month.</summary>
/// <param name="Key">The account, cost center and project.</param>
/// <param name="Month">The first day of the month.</param>
/// <param name="Amount">The amount, signed by the normal balance of the account.</param>
public sealed record BudgetActualRow(BudgetLineKey Key, DateOnly Month, decimal Amount);
