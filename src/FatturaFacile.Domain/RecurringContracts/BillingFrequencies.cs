// <copyright file="BillingFrequencies.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.RecurringContracts;

/// <summary>
/// The billing cycles of a recurring contract.
/// </summary>
public static class BillingFrequencies
{
    /// <summary>The value "monthly".</summary>
    public const string Monthly = "monthly";

    /// <summary>The value "quarterly".</summary>
    public const string Quarterly = "quarterly";

    /// <summary>The value "semi_annual".</summary>
    public const string SemiAnnual = "semi_annual";

    /// <summary>The value "annual".</summary>
    public const string Annual = "annual";

    /// <summary>The value "custom_days".</summary>
    public const string CustomDays = "custom_days";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Monthly, Quarterly, SemiAnnual, Annual, CustomDays];
}
