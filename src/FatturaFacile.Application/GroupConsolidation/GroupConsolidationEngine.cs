// <copyright file="GroupConsolidationEngine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Runs the three phases of the consolidation on an input that is already loaded.</summary>
public static class GroupConsolidationEngine
{
    /// <summary>Translates every entity.</summary>
    /// <param name="input">The run input.</param>
    /// <returns>The translations in node order.</returns>
    public static IReadOnlyList<GroupTranslation> Translate(GroupEngineInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        return
        [
            .. input.Nodes.Select(n => GroupCurrencyTranslator.Translate(
                n,
                input.PresentationCurrency,
                input.Rates.GetValueOrDefault(n.Id) ?? GroupRates.Identity,
                input.Packages.GetValueOrDefault(n.Id) ?? [])),
        ];
    }

    /// <summary>Translates and eliminates.</summary>
    /// <param name="input">The run input.</param>
    /// <returns>The outcome.</returns>
    public static GroupEngineResult Run(GroupEngineInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        var translations = Translate(input);
        var (reciprocal, pairs) = GroupReciprocalEliminator.Eliminate(input, translations);
        var (profitJournals, lotResults, upi, dta) = GroupUnrealizedProfit.Calculate(input.Lots, input.Nodes);
        var (investmentJournals, schedules, goodwill, nci) = GroupInvestmentEliminator.Eliminate(input, translations);
        return new GroupEngineResult
        {
            Translations = translations,
            Journals = [.. reciprocal.Concat(profitJournals).Concat(investmentJournals).Where(j => !j.IsEmpty)],
            Pairs = pairs,
            Schedules = schedules,
            Lots = lotResults,
            Totals = new ExecutionTotalsDto
            {
                Upi = GroupMath.Text(upi),
                Dta = GroupMath.Text(dta),
                Goodwill = GroupMath.Text(goodwill),
                Nci = GroupMath.Text(nci),
                Cta = GroupMath.Text(translations.Sum(t => t.Cta)),
            },
            Warnings =
            [
                .. pairs.Where(p => string.Equals(p.Status, "variance", StringComparison.Ordinal)).Select(p => new ExecutionWarningDto
                {
                    Code = "reciprocal_variance",
                    Params = new Dictionary<string, string>(StringComparer.Ordinal) { ["kind"] = p.Kind, ["a"] = p.NodeAName, ["b"] = p.NodeBName, ["residual"] = GroupMath.Text(p.Residual) },
                }),
            ],
        };
    }
}
