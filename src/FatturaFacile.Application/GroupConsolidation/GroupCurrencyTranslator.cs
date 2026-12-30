// <copyright file="GroupCurrencyTranslator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.GroupConsolidation;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Translates a trial balance: assets and liabilities at the closing rate, equity at the historical one, the result at the average one.</summary>
public static class GroupCurrencyTranslator
{
    private const string Asset = "asset";
    private const string Liability = "liability";
    private const string Equity = "equity";

    /// <summary>Translates the rows of an entity.</summary>
    /// <param name="node">The entity.</param>
    /// <param name="presentationCurrency">The presentation currency.</param>
    /// <param name="rates">The rates.</param>
    /// <param name="lines">The rows.</param>
    /// <returns>The translated balances.</returns>
    public static GroupTranslation Translate(GroupNodeInfo node, string presentationCurrency, GroupRates rates, IReadOnlyList<GroupTrialLine> lines)
    {
        ArgumentNullException.ThrowIfNull(node);
        ArgumentNullException.ThrowIfNull(rates);
        ArgumentNullException.ThrowIfNull(lines);
        var sameCurrency = string.Equals(node.Currency, presentationCurrency, StringComparison.Ordinal);
        var effective = sameCurrency ? GroupRates.Identity : rates;
        List<GroupTranslatedLine> translated = [.. lines.Select(l => Translated(l, effective))];
        var assets = Total(translated, n => string.Equals(n, Asset, StringComparison.Ordinal));
        var liabilities = -Total(translated, n => string.Equals(n, Liability, StringComparison.Ordinal));
        var equity = -Total(translated, n => string.Equals(n, Equity, StringComparison.Ordinal));
        var netIncome = -Total(translated, n => !IsBalanceSheet(n));
        var netAssets = assets - liabilities;
        return new GroupTranslation
        {
            NodeId = node.Id,
            LocalCurrency = node.Currency,
            PresentationCurrency = presentationCurrency,
            Rates = effective,
            Lines = translated,
            OpeningLines = [.. lines.Where(l => l.Opening is not null && !IsMemo(l) && IsBalanceSheet(l.Nature)).Select(l => OpeningLine(l, effective))],
            Assets = assets,
            Liabilities = liabilities,
            Equity = equity,
            NetIncome = netIncome,
            NetAssetsClosing = netAssets,
            Cta = sameCurrency ? 0m : netAssets - equity - netIncome,
        };
    }

    private static bool IsBalanceSheet(string nature) =>
        string.Equals(nature, Asset, StringComparison.Ordinal) || string.Equals(nature, Liability, StringComparison.Ordinal) || string.Equals(nature, Equity, StringComparison.Ordinal);

    private static bool IsMemo(GroupTrialLine line) => string.Equals(line.IcTag, GroupAccounts.InTransitTag, StringComparison.Ordinal);

    private static decimal Total(IEnumerable<GroupTranslatedLine> lines, Func<string, bool> nature) =>
        lines.Where(l => !l.IsMemo && nature(l.Nature)).Sum(l => l.Translated);

    private static GroupTranslatedLine Translated(GroupTrialLine line, GroupRates rates)
    {
        var type = "average";
        var rate = rates.Average;
        if (IsMemo(line) || string.Equals(line.Nature, Asset, StringComparison.Ordinal) || string.Equals(line.Nature, Liability, StringComparison.Ordinal))
        {
            type = "closing";
            rate = rates.Closing;
        }
        else if (string.Equals(line.Nature, Equity, StringComparison.Ordinal))
        {
            type = GroupConsolidationVocabulary.RateHistorical;
            rate = rates.Historical;
        }

        return Row(line, line.Balance, type, rate);
    }

    private static GroupTranslatedLine OpeningLine(GroupTrialLine line, GroupRates rates) => Row(line, line.Opening ?? 0m, "opening", rates.OpeningOrClosing);

    private static GroupTranslatedLine Row(GroupTrialLine line, decimal local, string rateType, decimal rate) => new()
    {
        AccountCode = line.AccountCode,
        GroupCode = line.GroupCode,
        Nature = line.Nature,
        Local = local,
        RateType = rateType,
        Rate = rate,
        Translated = GroupMath.Round(local * rate),
        CounterpartyNodeId = line.CounterpartyNodeId,
        IcTag = line.IcTag,
    };
}
