// <copyright file="BudgetScenarioKinds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Budgeting;

/// <summary>The kinds of a scenario version.</summary>
public static class BudgetScenarioKinds
{
    /// <summary>The best case.</summary>
    public const string BestCase = "best_case";

    /// <summary>The worst case.</summary>
    public const string WorstCase = "worst_case";

    /// <summary>A custom case.</summary>
    public const string Custom = "custom";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [BestCase, WorstCase, Custom];
}
