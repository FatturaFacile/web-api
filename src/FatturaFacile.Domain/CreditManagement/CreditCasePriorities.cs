// <copyright file="CreditCasePriorities.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CreditManagement;

/// <summary>The priorities of a collection case.</summary>
public static class CreditCasePriorities
{
    /// <summary>The lowest priority.</summary>
    public const string Low = "low";

    /// <summary>The usual priority.</summary>
    public const string Normal = "normal";

    /// <summary>The highest priority.</summary>
    public const string High = "high";

    /// <summary>Gets every priority.</summary>
    public static IReadOnlyList<string> All { get; } = [Low, Normal, High];

    /// <summary>Gets the rank of a priority on the worklist: the lower the number, the sooner the case.</summary>
    /// <param name="priority">The priority.</param>
    /// <returns>0 for high, 1 for normal and anything else, 2 for low.</returns>
    public static int Rank(string priority) =>
        priority switch
        {
            High => 0,
            Low => 2,
            _ => 1,
        };
}
