// <copyright file="BudgetForecastMethods.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Budgets;

/// <summary>
/// The methods that forecast the periods of the year that are still to come.
/// </summary>
public static class BudgetForecastMethods
{
    /// <summary>
    /// The remaining periods keep their budget (the default).
    /// </summary>
    public const string Budget = "budget";

    /// <summary>
    /// The remaining periods repeat the average of the periods that are over.
    /// </summary>
    public const string RunRate = "run_rate";

    /// <summary>
    /// Resolves the method of a request: an unknown or missing method is the budget.
    /// </summary>
    /// <param name="value">The requested method.</param>
    /// <returns>The method that applies.</returns>
    public static string Resolve(string? value) =>
        string.Equals(value?.Trim(), RunRate, StringComparison.OrdinalIgnoreCase) ? RunRate : Budget;
}
