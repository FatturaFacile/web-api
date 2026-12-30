// <copyright file="DssBridgeBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Builds the waterfall from the baseline to the actual.</summary>
/// <param name="ledger">The ledger reader.</param>
/// <param name="sales">The sales reader.</param>
/// <param name="budgets">The budget reader.</param>
public sealed class DssBridgeBuilder(DssLedgerReader ledger, DssSalesReader sales, DssBudgetReader budgets)
{
    /// <summary>Builds the bridge.</summary>
    /// <param name="filter">The filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bridge.</returns>
    internal async Task<DssBridgeDto> BuildAsync(DssFilter filter, CancellationToken cancellationToken)
    {
        var workspace = await ledger.LoadAsync(filter, cancellationToken).ConfigureAwait(false);
        var (priorFrom, priorTo) = filter.Comparison;
        var actual = DssPeriodFigures.Of(workspace.Facts, filter.From, filter.To);
        var actualUnits = (await sales.ReadAsync(workspace, filter.From, filter.To, cancellationToken).ConfigureAwait(false)).Units;
        DssPeriodFigures baseline;
        decimal baselineUnits;
        var fx = (Revenue: 0m, Ebitda: 0m);
        bool? budgetFound = null;

        if (filter.IsBudget)
        {
            var budget = await budgets.ReadAsync(workspace, cancellationToken).ConfigureAwait(false);
            baseline = new DssPeriodFigures { Revenue = budget.Revenue, Cogs = budget.Cogs, Opex = budget.Opex };
            baselineUnits = actualUnits;
            budgetFound = budget.Found;
        }
        else
        {
            baseline = DssPeriodFigures.Of(workspace.Facts, priorFrom, priorTo);
            baselineUnits = (await sales.ReadAsync(workspace, priorFrom, priorTo, cancellationToken).ConfigureAwait(false)).Units;
            fx = Translation(workspace, priorTo);
        }

        var unitBased = actualUnits > 0m && baselineUnits > 0m;
        (actualUnits, baselineUnits) = unitBased ? (actualUnits, baselineUnits) : (1m, 1m);

        // The actual side is at constant currency: reported figures minus the translation effect. Cost is split by its reported mix.
        var revenue = actual.Revenue - fx.Revenue;
        var cost = revenue - (actual.Ebitda - fx.Ebitda);
        var reported = actual.Cogs + actual.Opex;
        var cogs = reported == 0m ? 0m : cost * actual.Cogs / reported;

        var result = DssVarianceEngine.Decompose(
            new DssVarianceSide(baselineUnits, baseline.Revenue / baselineUnits, baseline.Cogs / baselineUnits, baseline.Opex),
            new DssVarianceSide(actualUnits, revenue / actualUnits, cogs / actualUnits, cost - cogs),
            fx.Ebitda,
            fx.Revenue);

        return new DssBridgeDto
        {
            Currency = filter.Currency,
            Baseline = new DssBaselineDto(filter.Baseline, priorFrom, priorTo, budgetFound),
            VolumeBasis = unitBased ? "invoice_items" : "unit_fallback",
            EbitdaBridge = result.EbitdaBridge,
            RevenueBridge = result.RevenueBridge,
            Summary = result.Summary,
            LineVariances = new Dictionary<string, DssLineVarianceDto>(StringComparer.Ordinal)
            {
                ["revenue"] = DssLineVarianceDto.Of(baseline.Revenue, actual.Revenue),
                ["cogs"] = DssLineVarianceDto.Of(baseline.Cogs, actual.Cogs),
                ["opex"] = DssLineVarianceDto.Of(baseline.Opex, actual.Opex),
                ["ebitda"] = DssLineVarianceDto.Of(baseline.Ebitda, actual.Ebitda),
            },
        };
    }

    /// <summary>Reported figures minus the same functional amounts translated at the closing rate of the baseline period.</summary>
    /// <param name="workspace">The workspace.</param>
    /// <param name="baselineEnd">The last day of the baseline.</param>
    /// <returns>The effects on revenue and EBITDA.</returns>
    private static (decimal Revenue, decimal Ebitda) Translation(DssWorkspace workspace, DateOnly baselineEnd)
    {
        var filter = workspace.Filter;
        var revenue = 0m;
        var ebitda = 0m;
        var groups = workspace.Facts
            .Where(f => f.Date >= filter.From && f.Date <= filter.To && DssLedgerMath.Counts(f) && (f.Category is DssCategory.Revenue or DssCategory.Cogs or DssCategory.Opex))
            .GroupBy(f => (f.FunctionalCurrency, f.Category));

        foreach (var group in groups)
        {
            var rate = workspace.Fx.Rate(group.Key.FunctionalCurrency, filter.Currency, baselineEnd) ?? 1m;
            var difference = group.Sum(f => f.Amount ?? 0m) - (group.Sum(f => f.AmountFunctional) * rate);
            ebitda -= difference;
            revenue -= group.Key.Category == DssCategory.Revenue ? difference : 0m;
        }

        return (Math.Round(revenue, 4, MidpointRounding.AwayFromZero), Math.Round(ebitda, 4, MidpointRounding.AwayFromZero));
    }
}
