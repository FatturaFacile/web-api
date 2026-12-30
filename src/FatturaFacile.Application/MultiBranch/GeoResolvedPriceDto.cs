// <copyright file="GeoResolvedPriceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MultiBranch;

/// <summary>The geographic price of one product line.</summary>
public sealed record GeoResolvedPriceDto
{
    /// <summary>Gets the geographic price list used.</summary>
    public Guid? PriceListId { get; init; }

    /// <summary>Gets the code of the list.</summary>
    public string? PriceListCode { get; init; }

    /// <summary>Gets the source, one of <see cref="GeoPriceSources"/>.</summary>
    public string Source { get; init; } = GeoPriceSources.BasePriceListMarkup;

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the unit price before the markup.</summary>
    public decimal BaseUnitPrice { get; init; }

    /// <summary>Gets the markup or discount applied.</summary>
    public decimal MarkupPct { get; init; }

    /// <summary>Gets the unit price.</summary>
    public decimal UnitPrice { get; init; }

    /// <summary>Gets the quantity.</summary>
    public decimal Quantity { get; init; }

    /// <summary>Gets the transport zone surcharge of the line.</summary>
    public decimal TransportSurcharge { get; init; }

    /// <summary>Gets the line amount without surcharge.</summary>
    public decimal LineSubtotal { get; init; }

    /// <summary>Gets the line amount with surcharge.</summary>
    public decimal LineTotal { get; init; }
}
