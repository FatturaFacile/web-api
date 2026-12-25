// <copyright file="DssSimulationBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Dss;

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Applies a scenario to the actuals of the period.</summary>
/// <param name="ledger">The ledger reader.</param>
/// <param name="operations">The operations reader.</param>
public sealed class DssSimulationBuilder(DssLedgerReader ledger, DssOperationsReader operations)
{
    /// <summary>Runs the simulation; nothing is stored.</summary>
    /// <param name="filter">The filter.</param>
    /// <param name="scenario">The scenario.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    internal async Task<DssSimulationDto> BuildAsync(DssFilter filter, DssScenarioInput scenario, CancellationToken cancellationToken)
    {
        var workspace = await ledger.LoadAsync(filter, cancellationToken).ConfigureAwait(false);
        var actual = DssPeriodFigures.Of(workspace.Facts, filter.From, filter.To);
        var fte = DssOperationsReader.Fte(filter, await operations.TimeAsync(workspace, cancellationToken).ConfigureAwait(false));
        var (revenueShare, costShare) = ForeignShares(workspace);
        var dso = actual.WorkingCapital!.DsoDays;
        var applied = new DssScenarioDto(
            scenario.PricePct ?? 0m,
            scenario.CogsPct ?? 0m,
            scenario.OpexPct ?? 0m,
            scenario.DsoDaysDelta ?? 0m,
            scenario.FxShiftPct ?? 0m,
            scenario.FteDelta ?? 0m);
        var result = WhatIfScenarioCalculator.Simulate(
            new WhatIfBaseline(
                (double)actual.Revenue,
                (double)actual.Cogs,
                (double)actual.Opex,
                (double)dso,
                (double)actual.NetCashFlow,
                actual.Days,
                (double)(fte?.AnnualCostPerFte ?? 0m),
                (double)revenueShare,
                (double)costShare),
            new WhatIfScenario(
                (double)applied.PricePct,
                (double)applied.CogsPct,
                (double)applied.OpexPct,
                (double)applied.DsoDaysDelta,
                (double)applied.FxShiftPct,
                (double)applied.FteDelta));

        return new DssSimulationDto
        {
            Currency = filter.Currency,
            Period = new DssRangeDto(filter.From, filter.To),
            Inputs = new Dictionary<string, decimal>(StringComparer.Ordinal)
            {
                ["revenue"] = actual.Revenue,
                ["cogs"] = actual.Cogs,
                ["opex"] = actual.Opex,
                ["dso_days"] = dso,
                ["net_cash_flow"] = actual.NetCashFlow,
                ["period_days"] = actual.Days,
                ["fte_annual_cost"] = fte?.AnnualCostPerFte ?? 0m,
                ["revenue_fx_share"] = revenueShare,
                ["cost_fx_share"] = costShare,
            },
            Scenario = applied,
            Baseline = result.Baseline,
            Simulated = result.Simulated,
            Delta = result.Delta,
        };
    }

    /// <summary>The share of revenue and of costs booked in another currency: the part exposed to a shift.</summary>
    /// <param name="workspace">The workspace.</param>
    /// <returns>The revenue and cost shares.</returns>
    private static (decimal Revenue, decimal Cost) ForeignShares(DssWorkspace workspace)
    {
        var filter = workspace.Filter;
        var facts = workspace.Facts
            .Where(f => f.Date >= filter.From && f.Date <= filter.To && DssLedgerMath.Counts(f))
            .ToList();

        decimal Share(Func<DssFact, bool> selector)
        {
            var selected = facts.Where(selector).ToList();
            var total = selected.Sum(f => Math.Abs(f.Amount ?? 0m));
            var foreign = selected.Where(f => !string.Equals(f.TransactionCurrency, filter.Currency, StringComparison.Ordinal)).Sum(f => Math.Abs(f.Amount ?? 0m));
            return total > 0m ? Math.Round(foreign / total, 4, MidpointRounding.AwayFromZero) : 0m;
        }

        return (Share(f => f.Category == DssCategory.Revenue), Share(f => f.Category is DssCategory.Cogs or DssCategory.Opex));
    }
}
