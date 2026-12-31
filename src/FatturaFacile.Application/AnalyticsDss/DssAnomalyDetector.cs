// <copyright file="DssAnomalyDetector.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Flags margin erosion, slower collections, concentration, budget overruns and outliers.</summary>
public static class DssAnomalyDetector
{
    private const string Critical = "CRITICAL";
    private const string Warning = "WARNING";
    private const string Info = "INFO";
    private const decimal ConcentrationPct = 25m;
    private const decimal MarginPoints = 3m;
    private const decimal DsoDays = 7m;
    private const decimal OverrunPct = 10m;
    private const double ZScore = 2d;
    private const int MinPoints = 6;

    private static readonly List<string> Severities = [Critical, Warning, Info];

    /// <summary>Detects the alerts, most severe first.</summary>
    /// <param name="facts">The facts.</param>
    /// <returns>The alerts.</returns>
    public static IReadOnlyList<DssAlertDto> Detect(DssAlertFacts facts)
    {
        ArgumentNullException.ThrowIfNull(facts);
        return
        [
            .. MarginErosion(facts)
                .Concat(DsoSpike(facts))
                .Concat(Concentration(facts))
                .Concat(Overruns(facts))
                .Concat(Outliers(facts))
                .OrderBy(a => Severities.IndexOf(a.Severity))
                .ThenBy(a => a.Code, StringComparer.Ordinal)
                .ThenBy(a => a.Metric, StringComparer.Ordinal),
        ];
    }

    private static IEnumerable<DssAlertDto> MarginErosion(DssAlertFacts facts)
    {
        if (facts.PriorGrossMarginPct is { } prior && prior - facts.GrossMarginPct >= MarginPoints)
        {
            var drop = prior - facts.GrossMarginPct;
            yield return new DssAlertDto("margin_erosion", drop >= MarginPoints * 2 ? Critical : Warning, "gross_margin_pct", Round(drop), MarginPoints, Compare(facts.GrossMarginPct, prior));
        }
    }

    private static IEnumerable<DssAlertDto> DsoSpike(DssAlertFacts facts)
    {
        if (facts.PriorDsoDays is { } prior && facts.DsoDays - prior >= DsoDays)
        {
            var rise = facts.DsoDays - prior;
            yield return new DssAlertDto("dso_spike", rise >= DsoDays * 2 ? Critical : Warning, "dso_days", Round(rise), DsoDays, Compare(facts.DsoDays, prior));
        }
    }

    private static IEnumerable<DssAlertDto> Concentration(DssAlertFacts facts)
    {
        var total = facts.Customers.Sum(c => c.Revenue);
        if (total <= 0m)
        {
            yield break;
        }

        foreach (var (id, label, revenue) in facts.Customers)
        {
            var share = revenue / total * 100m;
            if (share > ConcentrationPct)
            {
                var context = new Dictionary<string, object?>(StringComparer.Ordinal) { ["counterparty_id"] = id, ["label"] = label };
                yield return new DssAlertDto("customer_concentration", share > ConcentrationPct * 1.6m ? Critical : Warning, "customer_share_pct", Round(share), ConcentrationPct, context);
            }
        }
    }

    private static IEnumerable<DssAlertDto> Overruns(DssAlertFacts facts)
    {
        foreach (var (metric, budget, actual) in facts.BudgetLines.Where(l => l.Budget > 0m))
        {
            var overrun = (actual - budget) / budget * 100m;
            if (overrun > OverrunPct)
            {
                var context = new Dictionary<string, object?>(StringComparer.Ordinal) { ["budget"] = budget, ["actual"] = actual };
                yield return new DssAlertDto("budget_overrun", overrun > OverrunPct * 2 ? Critical : Warning, metric, Round(overrun), OverrunPct, context);
            }
        }
    }

    private static IEnumerable<DssAlertDto> Outliers(DssAlertFacts facts)
    {
        foreach (var (metric, values) in facts.Series.Where(s => s.Values.Count >= MinPoints))
        {
            var latest = values[^1];
            var history = values.Take(values.Count - 1).Select(v => (double)v).ToList();
            var mean = history.Average();
            var deviation = Math.Sqrt(history.Average(v => (v - mean) * (v - mean)));
            if (deviation <= 0d)
            {
                continue;
            }

            var score = ((double)latest - mean) / deviation;
            if (Math.Abs(score) >= ZScore)
            {
                var context = new Dictionary<string, object?>(StringComparer.Ordinal) { ["latest"] = latest, ["mean"] = Round((decimal)mean) };
                var severity = Math.Abs(score) >= ZScore * 1.5d ? Warning : Info;
                yield return new DssAlertDto("statistical_outlier", severity, metric, Round((decimal)score), 2m, context);
            }
        }
    }

    private static Dictionary<string, object?> Compare(decimal current, decimal prior) =>
        new(StringComparer.Ordinal) { ["current"] = current, ["prior"] = prior };

    private static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
