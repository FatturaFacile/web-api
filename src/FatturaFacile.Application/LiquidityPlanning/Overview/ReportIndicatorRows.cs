// <copyright file="ReportIndicatorRows.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.LiquidityPlanning.Common;
using FatturaFacile.Application.LiquidityPlanning.Forecast;

namespace FatturaFacile.Application.LiquidityPlanning.Overview;

/// <summary>The indicator rows of the report summary: label, baseline and, when a scenario is active, scenario value.</summary>
public static class ReportIndicatorRows
{
    /// <summary>Builds the rows.</summary>
    /// <param name="indicators">The indicators of the baseline and of the scenario.</param>
    /// <param name="texts">The texts.</param>
    /// <returns>The rows: the label, the baseline value and, with a scenario, the scenario value.</returns>
    public static IReadOnlyList<IReadOnlyList<string>> Build(IndicatorPairDto indicators, LiquidityTexts texts)
    {
        ArgumentNullException.ThrowIfNull(indicators);
        ArgumentNullException.ThrowIfNull(texts);
        var baseline = Pick(indicators.Baseline);
        var scenario = indicators.Scenario is null ? null : Pick(indicators.Scenario);
        List<IReadOnlyList<string>> rows = [];
        foreach (var (key, value) in baseline)
        {
            List<string> row = [texts.Get(key), value];
            if (scenario is not null)
            {
                row.Add(scenario.First(pair => string.Equals(pair.Key, key, StringComparison.Ordinal)).Value);
            }

            rows.Add(row);
        }

        return rows;
    }

    private static List<KeyValuePair<string, string>> Pick(IndicatorsDto indicators) =>
    [
        new("lpApi.export.dscr", indicators.Dscr.Value ?? "-"),
        new("lpApi.export.operating_cash_flow", indicators.Dscr.OperatingCashFlow),
        new("lpApi.export.debt_service", indicators.Dscr.DebtService.Total),
        new("lpApi.export.net_equity", indicators.Capital.NetEquity),
        new("lpApi.export.pfn", indicators.Pfn.Pfn),
        new("lpApi.export.ebitda", indicators.Pfn.Ebitda),
        new("lpApi.export.pfn_ebitda", indicators.Pfn.PfnEbitda ?? "-"),
    ];
}
