// <copyright file="BudgetVersionTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Budgeting;

/// <summary>The kinds of a budget version.</summary>
public static class BudgetVersionTypes
{
    /// <summary>The original budget of a fiscal year.</summary>
    public const string Budget = "budget";

    /// <summary>A revision of an approved budget.</summary>
    public const string Revised = "revised";

    /// <summary>A forecast.</summary>
    public const string Forecast = "forecast";

    /// <summary>A rolling forecast.</summary>
    public const string RollingForecast = "rolling_forecast";

    /// <summary>A what-if scenario.</summary>
    public const string Scenario = "scenario";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Budget, Revised, Forecast, RollingForecast, Scenario];
}
