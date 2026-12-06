// <copyright file="MappingTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The kinds of cross-standard account mapping (Laravel "in:direct,split,aggregation,reclassification").
/// </summary>
public static class MappingTypes
{
    /// <summary>
    /// One account maps to one account.
    /// </summary>
    public const string Direct = "direct";

    /// <summary>
    /// One account is split over several targets.
    /// </summary>
    public const string Split = "split";

    /// <summary>
    /// Several accounts are aggregated in one target.
    /// </summary>
    public const string Aggregation = "aggregation";

    /// <summary>
    /// The balance is reclassified to another class.
    /// </summary>
    public const string Reclassification = "reclassification";

    /// <summary>
    /// Gets every accepted mapping type.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Direct, Split, Aggregation, Reclassification];

    /// <summary>
    /// Determines whether a value is a mapping type.
    /// </summary>
    /// <param name="value">The candidate.</param>
    /// <returns><see langword="true"/> when the value is a mapping type.</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);
}
