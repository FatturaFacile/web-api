// <copyright file="RateTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AgentCommissions;

/// <summary>
/// The kinds of commission rule.
/// </summary>
public static class RateTypes
{
    /// <summary>Longest stored value.</summary>
    public const int MaxLength = 20;

    /// <summary>A percentage of the net amount, flat or in progressive tiers.</summary>
    public const string Percentage = "percentage";

    /// <summary>A fixed amount.</summary>
    public const string Fixed = "fixed";

    /// <summary>Gets every type.</summary>
    public static IReadOnlyList<string> All { get; } = [Percentage, Fixed];
}
