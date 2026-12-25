// <copyright file="HiddenReservesCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Domain.StatutoryFinancials;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Compares the statutory view with the true and fair view of the Swiss hidden reserves (Art. 959c CO).</summary>
public static class HiddenReservesCalculator
{
    /// <summary>Evaluates the configuration.</summary>
    /// <param name="standard">The accounting standard.</param>
    /// <param name="config">The configuration.</param>
    /// <param name="equity">The reported equity.</param>
    /// <param name="profit">The reported result.</param>
    /// <returns>The evaluation.</returns>
    public static JsonObject Evaluate(string standard, HiddenReservesConfig config, decimal equity, decimal profit)
    {
        ArgumentNullException.ThrowIfNull(config);
        if (!config.Enabled)
        {
            return new JsonObject { ["enabled"] = false };
        }

        var rate = SfMoney.Round((config.TaxRatePercent ?? 0m) / 100m);
        var items = new JsonArray();
        var hidden = 0m;
        foreach (var item in config.Items ?? [])
        {
            var amount = item.FerValue - item.BookValue;
            hidden += amount;
            items.Add(new JsonObject
            {
                ["label"] = item.Label,
                ["book_value"] = SfMoney.Text(item.BookValue),
                ["fer_value"] = SfMoney.Text(item.FerValue),
                ["hidden_reserve"] = SfMoney.Text(amount),
            });
        }

        var deferredTax = SfMoney.Round(Math.Max(hidden, 0m) * rate);
        var netRelease = (config.ReservesReleased ?? 0m) - (config.ReservesCreated ?? 0m);
        var fer = string.Equals(standard, StatutoryVocabulary.ChFer, StringComparison.Ordinal);
        return new JsonObject
        {
            ["enabled"] = true,
            ["tax_rate_percent"] = SfMoney.Text(config.TaxRatePercent ?? 0m),
            ["items"] = items,
            ["total_hidden_reserves"] = SfMoney.Text(hidden),
            ["deferred_tax_on_reserves"] = SfMoney.Text(deferredTax),
            ["statutory_view"] = new JsonObject { ["equity"] = SfMoney.Text(equity), ["profit"] = SfMoney.Text(profit) },
            ["fer_view"] = new JsonObject
            {
                ["equity"] = SfMoney.Text(equity + hidden - deferredTax),
                ["profit"] = SfMoney.Text(profit - SfMoney.Round(netRelease * (1m - rate))),
            },
            ["net_release"] = SfMoney.Text(netRelease),
            ["anhang_disclosure_required"] = netRelease > 0m,
            ["warnings"] = fer ? new JsonArray("hidden_reserves_not_permitted_fer") : [],
        };
    }
}
