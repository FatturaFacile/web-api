// <copyright file="CalculationModes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DownPayments;

/// <summary>
/// How the amount of an installment is stated.
/// </summary>
public static class CalculationModes
{
    /// <summary>A percentage of the contract.</summary>
    public const string Percentage = "percentage";

    /// <summary>A fixed net amount.</summary>
    public const string FixedNet = "fixed_net";

    /// <summary>A fixed gross amount.</summary>
    public const string FixedGross = "fixed_gross";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Percentage, FixedNet, FixedGross];
}
