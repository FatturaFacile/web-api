// <copyright file="MarginInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.PriceMargin;

/// <summary>The content of a margin calculation.</summary>
public sealed class MarginInput
{
    /// <summary>Gets the country code.</summary>
    public string? Country { get; init; }

    /// <summary>Gets the VAT rate in percent.</summary>
    public decimal? VatRate { get; init; }

    /// <summary>Gets the net cost.</summary>
    public decimal? Cost { get; init; }

    /// <summary>Gets the known value, see <see cref="MarginModes"/>.</summary>
    public string? Mode { get; init; }

    /// <summary>Gets the price, markup or margin, depending on the mode.</summary>
    public decimal? Value { get; init; }

    /// <summary>Gets the discount on the selling price, in percent.</summary>
    public decimal? DiscountPercent { get; init; }
}
