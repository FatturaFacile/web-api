// <copyright file="FinancialKpiCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Domain.Controlling;

namespace FatturaFacile.Application.Controlling.Kpis;

/// <summary>
/// Working capital ratios from the monthly snapshots (Laravel "FinancialKpiService"): averages use the opening and the closing
/// balance of the month; a ratio with an empty denominator is zero and is reported in the warnings.
/// </summary>
public static class FinancialKpiCalculator
{
    /// <summary>Gets the explanation of every ratio.</summary>
    public static IReadOnlyDictionary<string, string> Formulas { get; } = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["dso"] = "Average accounts receivable / credit sales in the period x days in the period",
        ["dpo"] = "Average accounts payable / credit purchases in the period x days in the period",
        ["ccn"] = "Inventory + accounts receivable - accounts payable",
        ["inventory_turnover"] = "COGS in the period / average inventory valuation",
        ["dio"] = "Average inventory valuation / COGS in the period x days in the period",
        ["ccc"] = "DIO + DSO - DPO",
    };

    /// <summary>Builds the report from the snapshots.</summary>
    /// <param name="snapshots">The snapshots, oldest first, including the one before the history.</param>
    /// <param name="months">The months of history.</param>
    /// <returns>The report.</returns>
    public static FinancialKpisDto Compute(IReadOnlyList<FinancialSnapshot> snapshots, int months)
    {
        ArgumentNullException.ThrowIfNull(snapshots);
        var history = snapshots.Select((snapshot, i) => Point(snapshot, i > 0 ? snapshots[i - 1] : null)).TakeLast(months).ToList();
        var current = history.Count > 0 ? history[^1] : null;
        var previous = history.Count > 1 ? history[^2] : null;
        return new FinancialKpisDto
        {
            AsOf = current?.SnapshotDate,
            Current = current,
            Previous = previous,
            Deltas = current is not null && previous is not null ? Deltas(current, previous) : null,
            CountbackDso = CountbackDso(snapshots),
            History = history,
        };
    }

    /// <summary>Computes the ratios of one snapshot.</summary>
    /// <param name="snapshot">The snapshot.</param>
    /// <param name="previous">The snapshot before it, or null.</param>
    /// <returns>The ratios.</returns>
    public static KpiPointDto Point(FinancialSnapshot snapshot, FinancialSnapshot? previous)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        var days = DateTime.DaysInMonth(snapshot.SnapshotDate.Year, snapshot.SnapshotDate.Month);
        var receivable = snapshot.AccountsReceivableBalance;
        var payable = snapshot.AccountsPayableBalance;
        var inventory = snapshot.InventoryValuationBalance;
        var averageReceivable = Average(receivable, previous?.AccountsReceivableBalance);
        var averagePayable = Average(payable, previous?.AccountsPayableBalance);
        var averageInventory = Average(inventory, previous?.InventoryValuationBalance);
        var purchases = snapshot.CreditPurchasesPeriod == 0m ? snapshot.CogsPeriod : snapshot.CreditPurchasesPeriod;
        var warnings = new List<string>();
        var dso = Quotient("dso", averageReceivable, snapshot.CreditSalesPeriod, days, warnings);
        var dpo = Quotient("dpo", averagePayable, purchases, days, warnings);
        var dio = Quotient("dio", averageInventory, snapshot.CogsPeriod, days, warnings);
        var turnover = Quotient("inventory_turnover", snapshot.CogsPeriod, averageInventory, 1, warnings);
        return new KpiPointDto
        {
            SnapshotDate = snapshot.SnapshotDate,
            FiscalYear = snapshot.FiscalYear,
            FiscalMonth = snapshot.FiscalMonth,
            DaysInPeriod = days,
            AccountsReceivable = receivable,
            AccountsPayable = payable,
            Inventory = inventory,
            Cash = snapshot.CashAndBankBalance,
            OverdueReceivables = snapshot.OverdueReceivablesBalance,
            OverdueReceivablesPercent = ControllingMath.Percent(snapshot.OverdueReceivablesBalance, receivable),
            Dso = dso,
            Dpo = dpo,
            Dio = dio,
            InventoryTurnover = turnover,
            Ccn = ControllingMath.Amount(inventory + receivable - payable),
            Ccc = ControllingMath.Ratio(dio + dso - dpo),
            Warnings = warnings,
        };
    }

    private static decimal Average(decimal now, decimal? before) => before is { } value ? (now + value) / 2m : now;

    private static decimal Quotient(string key, decimal numerator, decimal denominator, int multiplier, List<string> warnings)
    {
        if (denominator <= 0m)
        {
            warnings.Add(key + "_undefined");
            return 0m;
        }

        return ControllingMath.Ratio(numerator / denominator * multiplier);
    }

    private static KpiDeltasDto Deltas(KpiPointDto current, KpiPointDto previous) => new()
    {
        Dso = current.Dso - previous.Dso,
        Dpo = current.Dpo - previous.Dpo,
        Dio = current.Dio - previous.Dio,
        InventoryTurnover = current.InventoryTurnover - previous.InventoryTurnover,
        Ccn = current.Ccn - previous.Ccn,
        Ccc = current.Ccc - previous.Ccc,
    };

    /// <summary>The receivables are matched against the credit sales of the latest months, backwards: whole months count their days, the last one pro rata.</summary>
    /// <param name="snapshots">The snapshots, oldest first.</param>
    /// <returns>The days, or null without snapshots.</returns>
    private static decimal? CountbackDso(IReadOnlyList<FinancialSnapshot> snapshots)
    {
        if (snapshots.Count == 0)
        {
            return null;
        }

        var remaining = snapshots[^1].AccountsReceivableBalance;
        var days = 0m;
        for (var i = snapshots.Count - 1; i >= 0 && remaining > 0m; i--)
        {
            var sales = snapshots[i].CreditSalesPeriod;
            if (sales <= 0m)
            {
                continue;
            }

            var monthDays = DateTime.DaysInMonth(snapshots[i].SnapshotDate.Year, snapshots[i].SnapshotDate.Month);
            days += remaining >= sales ? monthDays : remaining / sales * monthDays;
            remaining -= sales;
        }

        return ControllingMath.Ratio(days);
    }
}
