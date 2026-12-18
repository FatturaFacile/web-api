// <copyright file="ShiftCategories.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HumanResources;

/// <summary>What a shift type stands for in the plan.</summary>
public static class ShiftCategories
{
    /// <summary>Working time with a start and an end.</summary>
    public const string Working = "working";

    /// <summary>An absence: it has neither start nor end and plans no working time.</summary>
    public const string Absence = "absence";

    /// <summary>On-call duty with a start and an end; it plans no working time.</summary>
    public const string OnCall = "on_call";

    /// <summary>Gets every category.</summary>
    public static IReadOnlyList<string> All { get; } = [Working, Absence, OnCall];

    /// <summary>Tells whether a category needs a start and an end time.</summary>
    /// <param name="category">The category.</param>
    /// <returns>True for working time and on-call duty.</returns>
    public static bool NeedsTimes(string? category) =>
        string.Equals(category, Working, StringComparison.Ordinal) || string.Equals(category, OnCall, StringComparison.Ordinal);
}
