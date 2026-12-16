// <copyright file="BudgetGranularities.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Budgeting;

/// <summary>The granularity a version is planned at.</summary>
public static class BudgetGranularities
{
    /// <summary>By month.</summary>
    public const string Monthly = "monthly";

    /// <summary>By quarter.</summary>
    public const string Quarterly = "quarterly";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Monthly, Quarterly];
}
