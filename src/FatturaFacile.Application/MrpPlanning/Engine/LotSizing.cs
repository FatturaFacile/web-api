// <copyright file="LotSizing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionPlanning;
using FatturaFacile.Domain.MrpPlanning;

namespace FatturaFacile.Application.MrpPlanning.Engine;

/// <summary>The lot sizing rules.</summary>
public static class LotSizing
{
    /// <summary>The order quantity of a net requirement: scrap first, then the lot rule.</summary>
    /// <param name="item">The item.</param>
    /// <param name="net">The net requirement.</param>
    /// <param name="window">The requirement of the supply window.</param>
    /// <returns>The quantity.</returns>
    public static decimal OrderQuantity(ItemPlanningData item, decimal net, decimal window = 0m)
    {
        ArgumentNullException.ThrowIfNull(item);
        var required = WithScrap(net, item.ScrapPercentage);
        return item.LotRule switch
        {
            MrpVocabulary.MinimumOrderQuantity => Lot(required, item.MinimumLot, multiple: null),
            MrpVocabulary.OrderMultiple => Lot(required, item.MinimumLot, item.Multiple),
            MrpVocabulary.EconomicOrderQuantity => Lot(required, Math.Max(item.MinimumLot, item.EconomicQuantity), item.Multiple),
            MrpVocabulary.FixedDaysOfSupply => Lot(Math.Max(required, WithScrap(window, item.ScrapPercentage)), item.MinimumLot, item.Multiple),
            _ => Quantity(required),
        };
    }

    /// <summary>The good output of an ordered quantity.</summary>
    /// <param name="quantity">The ordered quantity.</param>
    /// <param name="scrap">The scrap percentage.</param>
    /// <returns>The quantity.</returns>
    public static decimal GoodOutput(decimal quantity, decimal scrap) => Quantity(quantity / (1m + (scrap / 100m)));

    /// <summary>A quantity with its scrap added, rounded up to four decimals.</summary>
    /// <param name="quantity">The quantity.</param>
    /// <param name="scrap">The scrap percentage.</param>
    /// <returns>The quantity with its scrap.</returns>
    public static decimal WithScrap(decimal quantity, decimal scrap) =>
        scrap <= 0m ? Quantity(quantity) : Math.Ceiling(quantity * (1m + (scrap / 100m)) * 10000m) / 10000m;

    /// <summary>Rounds to the four decimals of a quantity.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The value with four decimals.</returns>
    public static decimal Quantity(decimal value) => Math.Round(value, 4, MidpointRounding.AwayFromZero);

    private static decimal Lot(decimal required, decimal minimum, decimal? multiple) => MrpLotSizing.Lots(required, minimum, multiple, maximum: null)[0];
}
