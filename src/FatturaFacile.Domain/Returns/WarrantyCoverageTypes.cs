// <copyright file="WarrantyCoverageTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Returns;

/// <summary>
/// What a warranty covers.
/// </summary>
public static class WarrantyCoverageTypes
{
    /// <summary>Parts and labour.</summary>
    public const string Full = "full";

    /// <summary>Parts only.</summary>
    public const string Parts = "parts";

    /// <summary>Labour only.</summary>
    public const string Labor = "labor";

    /// <summary>The terms of the coverage limit it.</summary>
    public const string Limited = "limited";

    /// <summary>Gets every coverage type.</summary>
    public static IReadOnlyList<string> All { get; } = [Full, Parts, Labor, Limited];

    /// <summary>
    /// Determines whether a value is a coverage type.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> for a known coverage type.</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);
}
