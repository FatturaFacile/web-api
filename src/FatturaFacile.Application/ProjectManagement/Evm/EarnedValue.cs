// <copyright file="EarnedValue.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Costing;
using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>
/// Earned value management of a project, as defined in the PMI standard: BAC is the approved cost budget; PV is BAC times
/// the planned percent complete and EV is BAC times the actual percent complete; AC is the approved cost; CV = EV - AC,
/// SV = EV - PV, CPI = EV / AC, SPI = EV / PV; EAC = BAC / CPI (the larger of BAC and AC while CPI is undefined),
/// ETC = EAC - AC (not below zero), VAC = BAC - EAC. Health is red below 0.85 and yellow below 0.95 of CPI or SPI.
/// </summary>
public static class EarnedValue
{
    private const decimal Red = 0.85m;
    private const decimal Yellow = 0.95m;

    /// <summary>Computes the figures from the budget, the completion ratios and the actual cost.</summary>
    /// <param name="bac">The budget at completion.</param>
    /// <param name="actualRatio">The actual completion, from 0 to 1.</param>
    /// <param name="plannedRatio">The planned completion, from 0 to 1.</param>
    /// <param name="actualCost">The actual cost.</param>
    /// <returns>The figures.</returns>
    public static EvmFigures Compute(decimal bac, decimal actualRatio, decimal plannedRatio, decimal actualCost)
    {
        var ev = bac * actualRatio;
        var pv = bac * plannedRatio;
        decimal? cpi = actualCost == 0m ? null : ev / actualCost;
        decimal? spi = pv == 0m ? null : ev / pv;
        var eac = cpi is > 0m ? bac / cpi.Value : Math.Max(bac, actualCost);
        var etc = Math.Max(eac - actualCost, 0m);
        return new EvmFigures(
            CostFigures.Amount(actualRatio * 100m),
            CostFigures.Amount(plannedRatio * 100m),
            CostFigures.Amount(bac),
            CostFigures.Amount(pv),
            CostFigures.Amount(ev),
            CostFigures.Amount(actualCost),
            CostFigures.Amount(ev - actualCost),
            CostFigures.Amount(ev - pv),
            cpi is { } c ? Math.Round(c, 4, MidpointRounding.AwayFromZero) : null,
            spi is { } s ? Math.Round(s, 4, MidpointRounding.AwayFromZero) : null,
            CostFigures.Amount(eac),
            CostFigures.Amount(etc),
            CostFigures.Amount(bac - eac),
            Health(cpi, spi));
    }

    /// <summary>
    /// Reads the actual and planned completion of a project: the progress of the tasks weighted by their estimated hours, and
    /// the share of their (baseline, else planned) duration elapsed; without estimated tasks the progress of the project and
    /// the share of its own dates.
    /// </summary>
    /// <param name="project">The project.</param>
    /// <param name="tasks">Its tasks.</param>
    /// <param name="asOf">The date.</param>
    /// <returns>The actual and the planned completion, from 0 to 1.</returns>
    public static (decimal Actual, decimal Planned) Ratios(PrjProject project, IEnumerable<PrjTask> tasks, DateOnly asOf)
    {
        ArgumentNullException.ThrowIfNull(project);
        ArgumentNullException.ThrowIfNull(tasks);
        var estimated = tasks.Where(t => t.EstimatedHours > 0m).ToList();
        if (estimated.Count == 0)
        {
            return (project.ProgressPercentage / 100m, ElapsedRatio(project.PlannedStartDate, project.PlannedEndDate, asOf));
        }

        var weights = estimated.Sum(t => t.EstimatedHours);
        var earned = estimated.Sum(t => t.EstimatedHours * (t.ProgressPercentage / 100m));
        var planned = estimated.Sum(t => t.EstimatedHours * ElapsedRatio(t.BaselineStartDate ?? t.PlannedStartDate, t.BaselineEndDate ?? t.PlannedEndDate, asOf));
        return (earned / weights, planned / weights);
    }

    /// <summary>Gives the share of a period elapsed at a date, both ends included.</summary>
    /// <param name="start">The first day.</param>
    /// <param name="end">The last day.</param>
    /// <param name="asOf">The date.</param>
    /// <returns>A ratio from 0 to 1.</returns>
    public static decimal ElapsedRatio(DateOnly start, DateOnly end, DateOnly asOf)
    {
        if (asOf < start)
        {
            return 0m;
        }

        if (asOf >= end)
        {
            return 1m;
        }

        var total = end.DayNumber - start.DayNumber + 1;
        var elapsed = asOf.DayNumber - start.DayNumber + 1;
        return (decimal)elapsed / total;
    }

    /// <summary>Rates the health from the indices.</summary>
    /// <param name="cpi">The cost performance index.</param>
    /// <param name="spi">The schedule performance index.</param>
    /// <returns>red, yellow or green.</returns>
    public static string Health(decimal? cpi, decimal? spi)
    {
        var indices = new[] { cpi, spi }.OfType<decimal>().ToList();
        return indices switch
        {
            _ when indices.Exists(i => i < Red) => "red",
            _ when indices.Exists(i => i < Yellow) => "yellow",
            _ => "green",
        };
    }

    /// <summary>Fits an index in the summary, which keeps it with two decimals and 1.00 for an undefined index.</summary>
    /// <param name="index">The index.</param>
    /// <returns>The index to store.</returns>
    public static decimal ForSummary(decimal? index) => index is null ? 1m : CostFigures.Amount(Math.Min(index.Value, 999.99m));
}
