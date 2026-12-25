// <copyright file="GroupGoodwillScheduler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.GroupConsolidation;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Builds the yearly schedule of a first consolidation difference: amortization and write-downs.</summary>
public static class GroupGoodwillScheduler
{
    private const int MaxYears = 60;

    /// <summary>Builds the schedule up to a fiscal year.</summary>
    /// <param name="amount">The absolute initial difference.</param>
    /// <param name="node">The entity.</param>
    /// <param name="toFiscalYear">The last year.</param>
    /// <param name="impairments">The write-downs by entity and year.</param>
    /// <returns>The rows.</returns>
    public static IReadOnlyList<GroupGoodwillRow> Schedule(
        decimal amount, GroupNodeInfo node, int toFiscalYear, IReadOnlyDictionary<(Guid NodeId, int Year), decimal> impairments)
    {
        ArgumentNullException.ThrowIfNull(node);
        ArgumentNullException.ThrowIfNull(impairments);
        List<GroupGoodwillRow> rows = [];
        var start = node.AcquisitionDate ?? new DateOnly(toFiscalYear, 1, 1);
        if (amount == 0m || start.Year > toFiscalYear)
        {
            return rows;
        }

        var annual = GroupMath.Round(amount / Math.Max(1, node.GoodwillYears ?? 5));
        var amortizes = string.Equals(node.GoodwillPolicy, GroupConsolidationVocabulary.GoodwillAmortize, StringComparison.Ordinal);
        var opening = GroupMath.Round(amount);
        var accumulated = 0m;
        for (var year = start.Year; year <= toFiscalYear && year - start.Year < MaxYears; year++)
        {
            var amortization = 0m;
            if (amortizes)
            {
                var fraction = year == start.Year ? YearFraction(start) : 1m;
                amortization = Math.Min(GroupMath.Round(annual * fraction), opening);
            }

            var impairment = Math.Max(0m, Math.Min(impairments.GetValueOrDefault((node.Id, year)), opening - amortization));
            var closing = opening - amortization - impairment;
            accumulated += amortization + impairment;
            rows.Add(new GroupGoodwillRow
            {
                FiscalYear = year,
                Opening = opening,
                Amortization = amortization,
                Impairment = impairment,
                Accumulated = accumulated,
                NetBookValue = closing,
            });
            opening = closing;
        }

        return rows;
    }

    private static decimal YearFraction(DateOnly start)
    {
        var days = DateTime.IsLeapYear(start.Year) ? 366 : 365;
        return (decimal)(days - start.DayOfYear + 1) / days;
    }
}
