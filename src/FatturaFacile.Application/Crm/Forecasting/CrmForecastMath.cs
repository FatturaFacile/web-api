// <copyright file="CrmForecastMath.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Crm.Forecasting;

/// <summary>Adds up deals and quotas.</summary>
public static class CrmForecastMath
{
    /// <summary>The day a deal counts on.</summary>
    /// <param name="deal">The deal.</param>
    /// <returns>The closing day of a closed deal, otherwise the expected one.</returns>
    public static DateOnly Day(CrmOpportunity deal)
    {
        ArgumentNullException.ThrowIfNull(deal);
        return Is(deal.Status, CrmOpportunityStatuses.Open) ? deal.ExpectedCloseDate : deal.ActualCloseDate ?? deal.ExpectedCloseDate;
    }

    /// <summary>The part of the quotas that falls in a range, by days.</summary>
    /// <param name="quotas">The quotas.</param>
    /// <param name="start">The first day.</param>
    /// <param name="end">The last day.</param>
    /// <returns>The amount.</returns>
    public static decimal Quota(IEnumerable<CrmSalesQuota> quotas, DateOnly start, DateOnly end)
    {
        ArgumentNullException.ThrowIfNull(quotas);
        var total = 0m;
        foreach (var quota in quotas)
        {
            var first = quota.PeriodStart > start ? quota.PeriodStart : start;
            var last = quota.PeriodEnd < end ? quota.PeriodEnd : end;
            if (last >= first)
            {
                total += quota.TargetAmount * (last.DayNumber - first.DayNumber + 1) / (quota.PeriodEnd.DayNumber - quota.PeriodStart.DayNumber + 1);
            }
        }

        return Math.Round(total, 2, MidpointRounding.ToEven);
    }

    /// <summary>Fills the figures of a range.</summary>
    /// <typeparam name="T">The kind of figures.</typeparam>
    /// <param name="figures">The figures to fill.</param>
    /// <param name="deals">The deals of the team or representative.</param>
    /// <param name="quotas">Their quotas.</param>
    /// <returns>The same figures.</returns>
    public static T Fill<T>(T figures, IReadOnlyList<CrmOpportunity> deals, IReadOnlyList<CrmSalesQuota> quotas)
        where T : CrmForecastFiguresDto
    {
        ArgumentNullException.ThrowIfNull(figures);
        ArgumentNullException.ThrowIfNull(deals);
        var within = deals.Where(d => Day(d) >= figures.Start && Day(d) <= figures.End).ToList();
        var open = within.Where(d => Is(d.Status, CrmOpportunityStatuses.Open) && !Is(d.ForecastCategory, CrmForecastCategories.Omitted)).ToList();
        var won = within.Where(d => Is(d.Status, CrmOpportunityStatuses.Won)).ToList();
        var lost = within.Where(d => Is(d.Status, CrmOpportunityStatuses.Lost)).ToList();
        decimal Category(string name) => open.Where(d => Is(d.ForecastCategory, name)).Sum(d => d.Amount);
        var commit = Category(CrmForecastCategories.Commit);
        var best = Category(CrmForecastCategories.BestCase);
        var closed = won.Sum(d => d.Amount);
        var weighted = open.Sum(d => d.Amount * d.Probability / 100m);
        var quota = Quota(quotas, figures.Start, figures.End);
        figures.Pipeline = CrmText.Money(Category(CrmForecastCategories.Pipeline));
        figures.BestCase = CrmText.Money(best);
        figures.Commit = CrmText.Money(commit);
        figures.ClosedWon = CrmText.Money(closed);
        figures.ClosedLost = CrmText.Money(lost.Sum(d => d.Amount));
        figures.WeightedOpen = CrmText.Money(weighted);
        figures.OpenCount = open.Count;
        figures.WonCount = won.Count;
        figures.LostCount = lost.Count;
        figures.Quota = CrmText.Money(quota);
        figures.CommitForecast = CrmText.Money(closed + commit);
        figures.BestCaseForecast = CrmText.Money(closed + commit + best);
        figures.WeightedForecast = CrmText.Money(closed + weighted);
        if (figures is CrmForecastTotalsDto totals)
        {
            totals.AttainmentPercent = Percent(closed, quota);
            totals.CommitAttainmentPercent = Percent(closed + commit, quota);
            totals.BestCaseAttainmentPercent = Percent(closed + commit + best, quota);
            totals.WeightedAttainmentPercent = Percent(closed + weighted, quota);
            totals.GapToQuota = CrmText.Money(quota - closed);
        }

        return figures;
    }

    /// <summary>A share in percent with two decimals.</summary>
    /// <param name="part">The part.</param>
    /// <param name="whole">The whole.</param>
    /// <returns>The percentage, "0.00" without a whole.</returns>
    public static string Percent(decimal part, decimal whole) =>
        (whole == 0m ? 0m : Math.Round(part * 100m / whole, 2, MidpointRounding.ToEven)).ToString("0.00", CultureInfo.InvariantCulture);

    private static bool Is(string value, string expected) => string.Equals(value, expected, StringComparison.Ordinal);
}
