// <copyright file="MarginModes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.PriceMargin;

/// <summary>The value the user knows next to the cost.</summary>
public static class MarginModes
{
    /// <summary>The net selling price.</summary>
    public const string Price = "price";

    /// <summary>The markup on cost, in percent.</summary>
    public const string Markup = "markup";

    /// <summary>The margin on the price, in percent.</summary>
    public const string Margin = "margin";
}
