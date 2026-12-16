// <copyright file="VarianceContract.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling.Variance;

/// <summary>The closed lists of values of the variance analysis.</summary>
public static class VarianceContract
{
    /// <summary>One month.</summary>
    public const string Monthly = "monthly";

    /// <summary>January to the month.</summary>
    public const string YearToDate = "ytd";

    /// <summary>The estimate of the whole year.</summary>
    public const string FullYear = "full_year_eac";

    /// <summary>The grouping by nature.</summary>
    public const string Nature = "nature";

    /// <summary>The grouping by country.</summary>
    public const string Geography = "geography";

    /// <summary>The grouping dimensions.</summary>
    public static readonly IReadOnlyList<string> Groups = [Nature, "cost_center", "job", "product_family", "customer", "agent", "department", Geography];

    /// <summary>The period modes.</summary>
    public static readonly IReadOnlyList<string> PeriodModes = [Monthly, YearToDate, FullYear];
}
