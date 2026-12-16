// <copyright file="BudgetContract.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling.Budgets;

/// <summary>The closed lists of values of the budgets (the constants of the Laravel models).</summary>
public static class BudgetContract
{
    /// <summary>The type of a yearly budget.</summary>
    public const string AnnualBudget = "annual_budget";

    /// <summary>The type of a rolling forecast.</summary>
    public const string RollingForecast = "rolling_forecast";

    /// <summary>The status of a plan that can still be edited.</summary>
    public const string Draft = "draft";

    /// <summary>The status of a plan waiting for approval.</summary>
    public const string Submitted = "submitted";

    /// <summary>The status of an approved plan.</summary>
    public const string Approved = "approved";

    /// <summary>The status of a frozen plan.</summary>
    public const string Locked = "locked";

    /// <summary>The distribution of an annual total in equal months.</summary>
    public const string EqualDriver = "equal_12";

    /// <summary>The distribution that follows the actuals of the previous year.</summary>
    public const string SeasonalityDriver = "prior_year_seasonality";

    /// <summary>The distribution by weights sent with the line.</summary>
    public const string WeightsDriver = "custom_weights";

    /// <summary>Months given one by one.</summary>
    public const string ManualDriver = "manual";

    /// <summary>The projection of the open months from the last closed ones.</summary>
    public const string RunRate = "run_rate";

    /// <summary>The projection of the open months from the budget.</summary>
    public const string BudgetMethod = "budget";

    /// <summary>The types of a plan.</summary>
    public static readonly IReadOnlyList<string> Types = [AnnualBudget, RollingForecast, "what_if_scenario"];

    /// <summary>The statuses of a plan.</summary>
    public static readonly IReadOnlyList<string> Statuses = [Draft, Submitted, Approved, Locked, "archived"];

    /// <summary>The distribution drivers of a line.</summary>
    public static readonly IReadOnlyList<string> Drivers = [EqualDriver, SeasonalityDriver, WeightsDriver, ManualDriver];

    /// <summary>The projection methods of a rolling forecast.</summary>
    public static readonly IReadOnlyList<string> Methods = [RunRate, BudgetMethod];
}
