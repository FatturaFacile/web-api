// <copyright file="MarginMath.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Application.AnalyticalAccounting.Entries;

namespace FatturaFacile.Application.AnalyticalAccounting.Reports;

/// <summary>Builds the contribution margin income statement from ledger lines (Laravel "ContributionMarginReportService::figures").</summary>
public static class MarginMath
{
    private const int Cents = 2;

    /// <summary>Sums the lines into the levels of the income statement.</summary>
    /// <param name="rows">The lines.</param>
    /// <returns>The statement.</returns>
    public static MarginStatementDto Statement(IEnumerable<LedgerRow> rows)
    {
        ArgumentNullException.ThrowIfNull(rows);
        var revenue = 0m;
        var variable = 0m;
        var fixedCosts = 0m;
        var indirect = 0m;
        var apportioned = 0m;
        var nonOperating = 0m;
        foreach (var row in rows)
        {
            switch (row.CostElementType)
            {
                case "REVENUE":
                    revenue += row.Amount;
                    break;
                case "VARIABLE_DIRECT":
                    variable += row.Amount;
                    break;
                case "FIXED_DIRECT":
                    fixedCosts += row.Amount;
                    break;
                case "INDIRECT_AUXILIARY" when string.Equals(row.EntryType, AnalyticalEntryTypes.StepDownApportionment, StringComparison.Ordinal):
                    apportioned += row.Amount;
                    break;
                case "INDIRECT_AUXILIARY":
                    indirect += row.Amount;
                    break;
                default:
                    nonOperating += row.Amount;
                    break;
            }
        }

        var margin1 = revenue - variable;
        var margin2 = margin1 - fixedCosts;
        var result = margin2 - indirect - apportioned;
        return new MarginStatementDto
        {
            OperatingRevenues = Round(revenue),
            DirectVariableCosts = Round(variable),
            ContributionMargin1 = Round(margin1),
            ContributionMargin1Pct = AnalyticalMoney.Percent(margin1, revenue),
            DirectFixedCosts = Round(fixedCosts),
            ContributionMargin2 = Round(margin2),
            ContributionMargin2Pct = AnalyticalMoney.Percent(margin2, revenue),
            IndirectCosts = Round(indirect),
            ApportionedCosts = Round(apportioned),
            OperatingResult = Round(result),
            OperatingResultPct = AnalyticalMoney.Percent(result, revenue),
            NonOperating = Round(nonOperating),
        };
    }

    private static decimal Round(decimal value) => Math.Round(value, Cents, MidpointRounding.AwayFromZero);
}
