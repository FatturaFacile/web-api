// <copyright file="CostClassifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.TransferPricing;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>
/// Classifies a cost of the provider (OECD Guidelines chapter VII): the rules of the agreements win over the keywords of
/// shareholder activities and pass-through costs; every other cost is eligible, direct for material and labour.
/// </summary>
public static class CostClassifier
{
    private static readonly string[] ShareholderKeywords =
    [
        "board meeting", "board of directors", "shareholder", "general meeting", "group consolidation", "statutory consolidation", "investor relations",
        "verwaltungsrat", "aktionär", "generalversammlung", "konzernabschluss",
        "consiglio di amministrazione", "assemblea dei soci", "azionista", "bilancio consolidato", "relazioni con gli investitori",
        "conseil d’administration", "actionnaire", "assemblée générale", "comptes consolidés",
    ];

    private static readonly string[] PassThroughKeywords =
    [
        "pass-through", "pass through", "on behalf of", "rebilled at cost", "re-invoiced at cost",
        "weiterverrechnet", "durchlaufposten", "ribaltato senza ricarico", "addebito a costo", "refacturé à l’identique", "sans marge",
    ];

    private static readonly string[] DirectNatures = ["direct_material", "direct_labor"];

    /// <summary>Classifies a cost.</summary>
    /// <param name="cost">The cost.</param>
    /// <param name="rules">The rules of the agreements, in order.</param>
    /// <returns>The classification code.</returns>
    public static string Classify(RunCost cost, IEnumerable<CostClassificationRule> rules)
    {
        ArgumentNullException.ThrowIfNull(cost);
        ArgumentNullException.ThrowIfNull(rules);
        var rule = rules.FirstOrDefault(r => r.Match.Count > 0 && r.Match.All(m => Matches(cost, m.Key, m.Value)));
        if (rule is not null)
        {
            return rule.Classification;
        }

        if (Contains(cost.Description, ShareholderKeywords))
        {
            return TransferPricingRunVocabulary.ShareholderExcluded;
        }

        var eligible = DirectNatures.Contains(cost.NatureType, StringComparer.Ordinal)
            ? TransferPricingRunVocabulary.EligibleDirect
            : TransferPricingRunVocabulary.EligibleIndirect;
        return Contains(cost.Description, PassThroughKeywords) ? TransferPricingRunVocabulary.PassThrough : eligible;
    }

    private static bool Matches(RunCost cost, string field, string expected) => field switch
    {
        "keyword" => Contains(cost.Description, [expected]),
        "cost_center_id" => string.Equals(cost.CostCenterId?.ToString() ?? string.Empty, expected, StringComparison.OrdinalIgnoreCase),
        "nature_type" => string.Equals(cost.NatureType, expected, StringComparison.Ordinal),
        "source_type" => string.Equals(cost.SourceType, expected, StringComparison.Ordinal),
        "account_code" => string.Equals(cost.AccountCode ?? string.Empty, expected, StringComparison.Ordinal),
        _ => false,
    };

    private static bool Contains(string? text, IEnumerable<string> needles) =>
        text is not null && needles.Any(n => !string.IsNullOrWhiteSpace(n) && text.Contains(n.Trim(), StringComparison.OrdinalIgnoreCase));
}
