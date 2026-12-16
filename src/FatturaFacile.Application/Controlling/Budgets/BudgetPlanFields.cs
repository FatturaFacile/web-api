// <copyright file="BudgetPlanFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Controlling.Budgets;

/// <summary>The fields shared by the creation and the change of a budget plan (Laravel "BudgetPlanRequest").</summary>
public abstract record BudgetPlanFields
{
    /// <summary>Gets the code (up to 40 characters, unique in the tenant).</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name (up to 160 characters).</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the fiscal year (2000 to 2100).</summary>
    public Optional<int?> FiscalYear { get; init; }

    /// <summary>Gets the type: annual_budget, rolling_forecast or what_if_scenario.</summary>
    public Optional<string?> PlanType { get; init; }

    /// <summary>Gets the currency (three letters).</summary>
    public Optional<string?> CurrencyCode { get; init; }

    /// <summary>Gets the last closed month.</summary>
    public Optional<int?> CutoffMonth { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
