// <copyright file="QuoteSimulationModes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// The what-if modes of the discount and margin simulation of a quote.
/// </summary>
public static class QuoteSimulationModes
{
    /// <summary>
    /// The effect of a given global discount percentage.
    /// </summary>
    public const string DiscountPercent = "discount_percent";

    /// <summary>
    /// The global discount that reaches a target margin percentage.
    /// </summary>
    public const string TargetMarginPercent = "target_margin_percent";

    /// <summary>
    /// The global discount that reaches a target total price.
    /// </summary>
    public const string TargetTotalPrice = "target_total_price";

    /// <summary>
    /// Gets every supported mode.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [DiscountPercent, TargetMarginPercent, TargetTotalPrice];

    /// <summary>
    /// Tells whether a mode is supported.
    /// </summary>
    /// <param name="mode">The mode.</param>
    /// <returns>True when supported.</returns>
    public static bool IsSupported(string? mode) => mode is not null && All.Contains(mode, StringComparer.Ordinal);
}
