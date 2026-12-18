// <copyright file="SnapshotRows.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.ProjectManagement.Costing;
using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>Builds the figures of the latest snapshot of a project or of a WBS node as the dashboards read them; without a snapshot only the flag is sent.</summary>
public static class SnapshotRows
{
    /// <summary>Builds the row of a snapshot.</summary>
    /// <param name="snapshot">The snapshot; none when the project was never computed.</param>
    /// <returns>The row, keyed like the response.</returns>
    public static IReadOnlyDictionary<string, object?> Of(PrjFinancialSnapshot? snapshot) =>
        snapshot is null ? new Dictionary<string, object?>(StringComparer.Ordinal) { ["has_snapshot"] = false } : Present(snapshot);

    /// <summary>Writes an amount with two decimals.</summary>
    /// <param name="value">The amount.</param>
    /// <returns>The text.</returns>
    public static string Amount(decimal value) => CostFigures.Amount(value).ToString("F2", CultureInfo.InvariantCulture);

    /// <summary>Writes a value with a fixed number of decimals; none stays none.</summary>
    /// <param name="value">The value.</param>
    /// <param name="decimals">The decimals.</param>
    /// <returns>The text.</returns>
    public static string? Fixed(decimal? value, int decimals) =>
        value?.ToString("F" + decimals.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);

    private static Dictionary<string, object?> Present(PrjFinancialSnapshot snapshot)
    {
        var manual = snapshot.ManualEtcOverride is { } estimate ? Amount(estimate) : null;
        return new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["has_snapshot"] = true,
            ["bac"] = Amount(snapshot.BudgetAtCompletion),
            ["committed"] = Amount(snapshot.CommittedCost),
            ["actual"] = Amount(snapshot.ActualCost),
            ["total_exposure"] = Amount(snapshot.CommittedCost + snapshot.ActualCost),
            ["pv"] = Amount(snapshot.PlannedValue),
            ["ev"] = Amount(snapshot.EarnedValue),
            ["cv"] = Amount(snapshot.CostVariance),
            ["sv"] = Amount(snapshot.ScheduleVariance),
            ["cpi"] = Fixed(snapshot.CostPerformanceIndex, 4),
            ["spi"] = Fixed(snapshot.SchedulePerformanceIndex, 4),
            ["cpi_light"] = FinancialEvm.TrafficLight(snapshot.CostPerformanceIndex),
            ["spi_light"] = FinancialEvm.TrafficLight(snapshot.SchedulePerformanceIndex),
            ["eac"] = Amount(snapshot.EstimateAtCompletion),
            ["etc"] = Amount(snapshot.EstimateToComplete),
            ["vac"] = Amount(snapshot.VarianceAtCompletion),
            ["budget_absorption_percent"] = Fixed(snapshot.BudgetAbsorptionPercent, 2),
            ["recognized_revenue"] = Amount(snapshot.RecognizedRevenue),
            ["gross_margin_amount"] = Amount(snapshot.GrossMarginAmount),
            ["gross_margin_percent"] = Fixed(snapshot.GrossMarginPercent, 2),
            ["manual_etc_override"] = manual,
        };
    }
}
