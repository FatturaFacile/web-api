// <copyright file="CurrencyRevaluationPeriodTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Treasury;

/// <summary>The length of the period a revaluation closes.</summary>
public static class CurrencyRevaluationPeriodTypes
{
    /// <summary>A month.</summary>
    public const string Monthly = "monthly";

    /// <summary>A quarter.</summary>
    public const string Quarterly = "quarterly";

    /// <summary>A year.</summary>
    public const string Annual = "annual";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Monthly, Quarterly, Annual];
}
