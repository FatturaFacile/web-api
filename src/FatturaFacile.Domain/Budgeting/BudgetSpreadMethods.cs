// <copyright file="BudgetSpreadMethods.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Budgeting;

/// <summary>The rules that allocate an amount over periods.</summary>
public static class BudgetSpreadMethods
{
    /// <summary>The same amount in every period.</summary>
    public const string Even = "even";

    /// <summary>In proportion to the seasonal weights of the version.</summary>
    public const string Seasonal = "seasonal";

    /// <summary>One percentage per period.</summary>
    public const string Percentage = "percentage";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Even, Seasonal, Percentage];
}
