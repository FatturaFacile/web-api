// <copyright file="RebateAccrualFrequencies.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Rebates;

/// <summary>
/// How often the rebate of a supplier agreement is accrued.
/// </summary>
public static class RebateAccrualFrequencies
{
    /// <summary>Every month.</summary>
    public const string Monthly = "monthly";

    /// <summary>Every quarter.</summary>
    public const string Quarterly = "quarterly";

    /// <summary>On the dates the user chooses.</summary>
    public const string Custom = "custom";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Monthly, Quarterly, Custom];
}
