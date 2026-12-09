// <copyright file="PeriodTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AgentCommissions;

/// <summary>
/// The kinds of period of a commission statement.
/// </summary>
public static class PeriodTypes
{
    /// <summary>Longest stored value.</summary>
    public const int MaxLength = 20;

    /// <summary>A calendar month.</summary>
    public const string Monthly = "monthly";

    /// <summary>A calendar quarter.</summary>
    public const string Quarterly = "quarterly";

    /// <summary>Any period.</summary>
    public const string Custom = "custom";

    /// <summary>Gets every period type.</summary>
    public static IReadOnlyList<string> All { get; } = [Monthly, Quarterly, Custom];
}
