// <copyright file="CrmLeadRatings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Crm;

/// <summary>The ratings of a lead.</summary>
public static class CrmLeadRatings
{
    /// <summary>The "hot" value.</summary>
    public const string Hot = "hot";

    /// <summary>The "warm" value.</summary>
    public const string Warm = "warm";

    /// <summary>The "cold" value.</summary>
    public const string Cold = "cold";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Hot, Warm, Cold];
}
