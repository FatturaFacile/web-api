// <copyright file="ValuationMethods.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// The stock valuation methods (the legacy "ValuationMethod" enum): the canonical names and the spellings that are accepted as input.
/// </summary>
public static class ValuationMethods
{
    /// <summary>
    /// First in, first out.
    /// </summary>
    public const string Fifo = "fifo";

    /// <summary>
    /// The perpetual weighted average (spelled "moving_average" by the valuation report).
    /// </summary>
    public const string WeightedAverage = "weighted_average";

    /// <summary>
    /// The standard cost of the item.
    /// </summary>
    public const string StandardCost = "standard_cost";

    /// <summary>
    /// Gets every spelling that an input field accepts.
    /// </summary>
    public static IReadOnlyList<string> AcceptedInputs { get; } = [Fifo, WeightedAverage, StandardCost, "moving_average", "FIFO", "AVCO", "STANDARD"];

    /// <summary>
    /// Gets the spellings the report accepts to force one method.
    /// </summary>
    public static IReadOnlyList<string> ReportInputs { get; } = [Fifo, "moving_average", StandardCost];

    /// <summary>
    /// Turns a stored or sent spelling into the canonical name.
    /// </summary>
    /// <param name="value">The spelling (case is ignored, "avco", "wac" and "moving_average" are weighted average, "standard" is standard cost).</param>
    /// <returns>The canonical name, or <see langword="null"/> for an empty or unknown spelling.</returns>
    public static string? Normalize(string? value) => value?.Trim().ToUpperInvariant() switch
    {
        "FIFO" => Fifo,
        "WEIGHTED_AVERAGE" or "MOVING_AVERAGE" or "AVCO" or "WAC" => WeightedAverage,
        "STANDARD_COST" or "STANDARD" => StandardCost,
        _ => null,
    };

    /// <summary>
    /// Gets the method of an item: its own, else the one of its category, else the weighted average.
    /// </summary>
    /// <param name="itemMethod">The method of the item itself.</param>
    /// <param name="categoryMethod">The method of the category.</param>
    /// <returns>The method and where it comes from ("item", "category" or "default").</returns>
    public static (string Method, string Source) Effective(string? itemMethod, string? categoryMethod)
    {
        if (Normalize(itemMethod) is { } own)
        {
            return (own, "item");
        }

        return Normalize(categoryMethod) is { } inherited ? (inherited, "category") : (WeightedAverage, "default");
    }
}
