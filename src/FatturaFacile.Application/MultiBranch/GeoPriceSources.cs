// <copyright file="GeoPriceSources.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Where the unit price of a resolved price comes from.</summary>
public static class GeoPriceSources
{
    /// <summary>A specific item price of the geographic list.</summary>
    public const string ItemOverride = "item_override";

    /// <summary>The base price adjusted by the regional markup or discount.</summary>
    public const string BasePriceListMarkup = "base_price_list_markup";
}
