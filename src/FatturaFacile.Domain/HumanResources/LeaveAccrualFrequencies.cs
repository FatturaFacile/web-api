// <copyright file="LeaveAccrualFrequencies.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HumanResources;

/// <summary>How often leave accrues.</summary>
public static class LeaveAccrualFrequencies
{
    /// <summary>A twelfth of the yearly entitlement every month.</summary>
    public const string Monthly = "monthly";

    /// <summary>The whole entitlement once a year.</summary>
    public const string Yearly = "yearly";

    /// <summary>Nothing accrues (leave types only).</summary>
    public const string None = "none";

    /// <summary>Gets the values of a leave type.</summary>
    public static IReadOnlyList<string> ForTypes { get; } = [Monthly, Yearly, None];

    /// <summary>Gets the values of an accrual policy.</summary>
    public static IReadOnlyList<string> ForPolicies { get; } = [Monthly, Yearly];
}
