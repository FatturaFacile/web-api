// <copyright file="DiscountCascade.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Catalog;

namespace FatturaFacile.Application.Pricing.Resolution;

/// <summary>
/// A discount cascade written the commercial way: "20+5+2". MULTIPLICATIVE chains each step on the price left by the
/// previous one (100 - 20% - 5% = 76); ADDITIVE sums the steps into one percentage (100 - (20% + 5%) = 75).
/// </summary>
public sealed class DiscountCascade
{
    private readonly IReadOnlyList<decimal> _steps;

    private DiscountCascade(IReadOnlyList<decimal> steps, string mode)
    {
        _steps = steps;
        Mode = mode;
    }

    /// <summary>Gets the discount mode.</summary>
    public string Mode { get; }

    /// <summary>Gets a value indicating whether the cascade has no step.</summary>
    public bool IsEmpty => _steps.Count == 0;

    /// <summary>
    /// Parses a cascade; a malformed step is ignored, since the stored cascades are validated when they are written.
    /// </summary>
    /// <param name="notation">The cascade ("20+5", with "." or "," decimals), or <see langword="null"/>.</param>
    /// <param name="mode">The discount mode; an unknown mode is multiplicative.</param>
    /// <returns>The cascade.</returns>
    public static DiscountCascade Parse(string? notation, string? mode = null)
    {
        var steps = new List<decimal>();
        foreach (var part in (notation ?? string.Empty).Replace(" ", string.Empty, StringComparison.Ordinal).Replace(',', '.').Split('+'))
        {
            if (decimal.TryParse(part, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var step) && step is >= 0m and <= 100m)
            {
                steps.Add(PricingMath.Truncate(step, 4));
            }
        }

        var resolved = string.Equals(mode, DiscountModes.Additive, StringComparison.Ordinal) ? DiscountModes.Additive : DiscountModes.Multiplicative;
        return new DiscountCascade(steps, resolved);
    }

    /// <summary>
    /// Gets the single percentage the cascade is worth (0 to 100, four decimals).
    /// </summary>
    /// <returns>The percentage.</returns>
    public decimal EffectivePercent()
    {
        if (string.Equals(Mode, DiscountModes.Additive, StringComparison.Ordinal))
        {
            return Math.Min(100m, _steps.Sum());
        }

        var factor = _steps.Aggregate(1m, (current, step) => PricingMath.Truncate(current * (1m - PricingMath.Truncate(step / 100m, 8)), 8));
        return PricingMath.Truncate((1m - factor) * 100m, 4);
    }

    /// <summary>
    /// Applies the cascade to a price.
    /// </summary>
    /// <param name="price">The price.</param>
    /// <returns>The price after the cascade, four decimals.</returns>
    public decimal Apply(decimal price)
    {
        if (string.Equals(Mode, DiscountModes.Additive, StringComparison.Ordinal))
        {
            return PricingMath.Truncate(price * (1m - PricingMath.Truncate(EffectivePercent() / 100m, 8)), 4);
        }

        var current = PricingMath.Truncate(price, 8);
        foreach (var step in _steps)
        {
            current = PricingMath.Truncate(current * (1m - PricingMath.Truncate(step / 100m, 8)), 8);
        }

        return PricingMath.Truncate(current, 4);
    }

    /// <summary>
    /// Writes the cascade back in its notation ("20+5").
    /// </summary>
    /// <returns>The notation, empty for an empty cascade.</returns>
    public string Notation() =>
        string.Join('+', _steps.Select(step => step.ToString("0.####", CultureInfo.InvariantCulture)));
}
