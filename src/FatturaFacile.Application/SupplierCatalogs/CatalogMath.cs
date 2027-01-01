// <copyright file="CatalogMath.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Price arithmetic of the supplier catalog.</summary>
public static class CatalogMath
{
    /// <summary>Runs the unit list operation.</summary>
    /// <param name="listPrice">The list price.</param>
    /// <param name="multiplier">The multiplier.</param>
    /// <returns>The result of the unit list operation.</returns>
    public static decimal UnitList(decimal listPrice, int multiplier) => multiplier > 1 ? listPrice / multiplier : listPrice;

    /// <summary>Runs the cascade operation.</summary>
    /// <param name="unitList">The unit list.</param>
    /// <param name="discounts">The discounts.</param>
    /// <param name="decimaldiscounts">The decimaldiscounts.</param>
    /// <returns>The result of the cascade operation.</returns>
    public static decimal Cascade(decimal unitList, params decimal[] discounts)
    {
        ArgumentNullException.ThrowIfNull(discounts);
        var net = unitList;
        foreach (var percent in discounts)
        {
            net *= 1m - (Math.Clamp(percent, 0m, 100m) / 100m);
        }

        return net;
    }

    /// <summary>Runs the net operation.</summary>
    /// <param name="listPrice">The list price.</param>
    /// <param name="multiplier">The multiplier.</param>
    /// <param name="isNetPrice">The is net price.</param>
    /// <param name="terms">The terms.</param>
    /// <returns>The result of the net operation.</returns>
    public static decimal Net(decimal listPrice, int multiplier, bool isNetPrice, DiscountTerms? terms)
    {
        if (terms?.NetOverridePrice is { } fixedPrice)
        {
            return Round(fixedPrice);
        }

        var unit = UnitList(listPrice, Math.Max(1, terms?.MultiplierOverride ?? multiplier));
        return Round(isNetPrice || terms is null ? unit : Cascade(unit, terms.Discount1, terms.Discount2, terms.Discount3));
    }

    /// <summary>Runs the delta percent operation.</summary>
    /// <param name="oldPrice">The old price.</param>
    /// <param name="newPrice">The new price.</param>
    /// <returns>The result of the delta percent operation.</returns>
    public static decimal DeltaPercent(decimal oldPrice, decimal newPrice)
    {
        decimal fromNothing = newPrice > 0m ? 100m : 0m;
        return oldPrice <= 0m ? fromNothing : Math.Round((newPrice - oldPrice) / oldPrice * 100m, 3, MidpointRounding.AwayFromZero);
    }

    /// <summary>Runs the sale preserving margin operation.</summary>
    /// <param name="oldCost">The old cost.</param>
    /// <param name="oldSale">The old sale.</param>
    /// <param name="newCost">The new cost.</param>
    /// <returns>The result of the sale preserving margin operation.</returns>
    public static decimal? SalePreservingMargin(decimal oldCost, decimal oldSale, decimal newCost)
    {
        if (oldSale <= 0m)
        {
            return null;
        }

        var margin = (oldSale - oldCost) / oldSale;
        return margin >= 1m ? null : Math.Round(newCost / (1m - margin), 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>Runs the sale preserving amount operation.</summary>
    /// <param name="oldCost">The old cost.</param>
    /// <param name="oldSale">The old sale.</param>
    /// <param name="newCost">The new cost.</param>
    /// <returns>The result of the sale preserving amount operation.</returns>
    public static decimal? SalePreservingAmount(decimal oldCost, decimal oldSale, decimal newCost) =>
        oldSale <= 0m ? null : Math.Round(oldSale + (newCost - oldCost), 2, MidpointRounding.AwayFromZero);

    /// <summary>Runs the margin percent operation.</summary>
    /// <param name="cost">The cost.</param>
    /// <param name="sale">The sale.</param>
    /// <returns>The result of the margin percent operation.</returns>
    public static decimal? MarginPercent(decimal? cost, decimal? sale) =>
        cost is { } c && sale is { } s && s > 0m ? Math.Round((s - c) / s * 100m, 2, MidpointRounding.AwayFromZero) : null;

    /// <summary>Runs the round operation.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The result of the round operation.</returns>
    public static decimal Round(decimal value) => Math.Round(value, 4, MidpointRounding.AwayFromZero);
}
