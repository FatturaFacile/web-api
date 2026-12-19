// <copyright file="PayrollWithholdingPeriodTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The periods a withholding tax statement can cover.</summary>
public static class PayrollWithholdingPeriodTypes
{
    /// <summary>A month.</summary>
    public const string Monthly = "monthly";

    /// <summary>A quarter.</summary>
    public const string Quarterly = "quarterly";

    /// <summary>A year.</summary>
    public const string Annual = "annual";

    /// <summary>Gets every period type.</summary>
    public static IReadOnlyList<string> All { get; } = [Monthly, Quarterly, Annual];

    /// <summary>Gives the highest period number of a period type.</summary>
    /// <param name="periodType">The period type.</param>
    /// <returns>12 for monthly, 4 for quarterly and 1 otherwise.</returns>
    public static int Maximum(string? periodType) => periodType switch
    {
        Monthly => 12,
        Quarterly => 4,
        _ => 1,
    };

    /// <summary>Gives the first and last month a period covers.</summary>
    /// <param name="periodType">The period type.</param>
    /// <param name="period">The period number.</param>
    /// <returns>The first and last month.</returns>
    public static (int First, int Last) Months(string periodType, int period) => periodType switch
    {
        Monthly => (period, period),
        Quarterly => ((period * 3) - 2, period * 3),
        _ => (1, 12),
    };
}
