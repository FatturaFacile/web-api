// <copyright file="ChildcareSubsidyMethods.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Childcare;

/// <summary>The calculation methods of a subsidy rule.</summary>
public static class ChildcareSubsidyMethods
{
    /// <summary>A fixed amount for each attended day.</summary>
    public const string FixedPerDay = "fixed_per_day";

    /// <summary>An amount per day chosen by an income bracket.</summary>
    public const string IncomeBracketsPerDay = "income_brackets_per_day";

    /// <summary>A percentage of the gross fees chosen by an income bracket.</summary>
    public const string IncomeBracketsPercentage = "income_brackets_percentage";

    /// <summary>Gets every method.</summary>
    public static IReadOnlyList<string> All { get; } = [FixedPerDay, IncomeBracketsPerDay, IncomeBracketsPercentage];
}
