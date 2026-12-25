// <copyright file="CogsAllocation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Turns the Swiss income statement by nature into the one by function.</summary>
public static class CogsAllocation
{
    /// <summary>Allocates a share of personnel, other expenses and depreciation to the cost of goods sold.</summary>
    /// <param name="totalCost">The amounts by nature.</param>
    /// <param name="shares">The shares in percent, by "personnel", "other_opex" and "depr".</param>
    /// <returns>The amounts by function.</returns>
    public static IReadOnlyDictionary<string, decimal> Convert(IReadOnlyDictionary<string, decimal> totalCost, IReadOnlyDictionary<string, decimal> shares)
    {
        ArgumentNullException.ThrowIfNull(totalCost);
        ArgumentNullException.ThrowIfNull(shares);
        decimal Nature(string key) => totalCost.Of("ch.is.tc." + key);
        var cogs = Nature("material");
        var administration = 0m;
        foreach (var key in (string[])["personnel", "other_opex", "depr"])
        {
            var share = Math.Clamp(shares.Of(key), 0m, 100m);
            var toCogs = SfMoney.Round(Nature(key) * SfMoney.Round(share / 100m));
            cogs += toCogs;
            administration += Nature(key) - toCogs;
        }

        const string prefix = "ch.is.cs.";
        return new Dictionary<string, decimal>(StringComparer.Ordinal)
        {
            [prefix + "rev"] = Nature("rev"),
            [prefix + "cogs"] = cogs - Nature("inv_change") - Nature("own_work"),
            [prefix + "admin_sales"] = administration,
            [prefix + "fin_exp"] = Nature("fin_exp"),
            [prefix + "fin_inc"] = Nature("fin_inc"),
            [prefix + "nonop"] = Nature("nonop"),
            [prefix + "extra"] = Nature("extra"),
            [prefix + "tax"] = Nature("tax"),
        };
    }
}
