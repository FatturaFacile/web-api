// <copyright file="BudgetVarianceGroupings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.Variance;

/// <summary>The groupings of the reports.</summary>
public static class BudgetVarianceGroupings
{
    /// <summary>By account.</summary>
    public const string Account = "account";

    /// <summary>By cost center.</summary>
    public const string CostCenter = "cost_center";

    /// <summary>By project.</summary>
    public const string Project = "project";

    /// <summary>By fiscal period.</summary>
    public const string Period = "period";

    /// <summary>Gets the groupings of the variance and of the comparison.</summary>
    public static IReadOnlyList<string> All { get; } = [Account, CostCenter, Project, Period];

    /// <summary>Gets the groupings of the volume and price analysis.</summary>
    public static IReadOnlyList<string> Dimensions { get; } = [Account, CostCenter, Project];
}
