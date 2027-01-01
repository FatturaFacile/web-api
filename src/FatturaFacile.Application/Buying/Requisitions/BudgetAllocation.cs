// <copyright file="BudgetAllocation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// The budget found for a cost center.
/// </summary>
/// <param name="HasBudget">Whether a budget exists.</param>
/// <param name="Allocated">The allocated amount.</param>
/// <param name="Currency">The currency of the budget.</param>
/// <param name="Source">The module that holds the budget.</param>
public sealed record BudgetAllocation(bool HasBudget, decimal Allocated, string Currency, string Source)
{
    /// <summary>The budgeting module.</summary>
    public const string Budgeting = "mod_053_budgeting";

    /// <summary>The controlling module.</summary>
    public const string Controlling = "mod_064_controlling";

    /// <summary>The general ledger budgets.</summary>
    public const string GeneralLedger = "mod_022_gl_budget";

    /// <summary>No budget.</summary>
    public const string None = "none";
}
