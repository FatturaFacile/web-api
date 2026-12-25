// <copyright file="DssOverviewBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Builds the scorecard, the alerts and the cash conversion cycle.</summary>
/// <param name="ledger">The ledger reader.</param>
/// <param name="sales">The sales reader.</param>
/// <param name="operations">The operations reader.</param>
/// <param name="budgets">The budget reader.</param>
/// <param name="master">The master data.</param>
public sealed class DssOverviewBuilder(DssLedgerReader ledger, DssSalesReader sales, DssOperationsReader operations, DssBudgetReader budgets, DssMasterData master)
{
    private const string Currency = "currency";
    private const string Percent = "percent";
    private const string Days = "days";
    private const string Financial = "financial";
    private const string Customer = "customer";
    private const string Efficiency = "efficiency";

    /// <summary>Builds the overview.</summary>
    /// <param name="filter">The filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The overview.</returns>
    internal async Task<DssOverviewDto> BuildAsync(DssFilter filter, CancellationToken cancellationToken)
    {
        var workspace = await ledger.LoadAsync(filter, cancellationToken).ConfigureAwait(false);
        var current = DssPeriodFigures.Of(workspace.Facts, filter.From, filter.To);
        var (priorFrom, priorTo) = filter.Comparison;
        var baseline = filter.IsBudget
            ? await BudgetFiguresAsync(workspace, cancellationToken).ConfigureAwait(false)
            : DssPeriodFigures.Of(workspace.Facts, priorFrom, priorTo);

        // Retention always compares with a real period: the prior year when the baseline is the budget.
        var (retentionFrom, retentionTo) = filter.IsBudget ? (filter.From.AddYears(-1), filter.To.AddYears(-1)) : (priorFrom, priorTo);
        var commercial = await sales.ReadAsync(workspace, filter.From, filter.To, cancellationToken).ConfigureAwait(false);
        var priorCommercial = await sales.ReadAsync(workspace, retentionFrom, retentionTo, cancellationToken).ConfigureAwait(false);
        var winRate = await sales.WinRateAsync(filter.From, filter.To, cancellationToken).ConfigureAwait(false);
        var priorWinRate = await sales.WinRateAsync(retentionFrom, retentionTo, cancellationToken).ConfigureAwait(false);
        var time = await operations.TimeAsync(workspace, cancellationToken).ConfigureAwait(false);
        var stock = await operations.StockAsync(workspace, cancellationToken).ConfigureAwait(false);
        var fte = DssOperationsReader.Fte(filter, time);
        var customers = commercial.Customers;
        var names = await master.ContactNamesAsync([.. customers.Keys], cancellationToken).ConfigureAwait(false);
        var series = DssLedgerMath.Monthly(workspace.Facts, new DateOnly(filter.To.Year, filter.To.Month, 1).AddMonths(-11), filter.To);

        var scorecard = new DssScorecardDto(
            FinancialKpis(filter, current, baseline, series),
            CustomerKpis(current, baseline, Retention(customers, priorCommercial.Customers), Concentration(customers), winRate, priorWinRate),
            EfficiencyKpis(current, baseline, fte));
        var alerts = DssAnomalyDetector.Detect(AlertFacts(filter, current, baseline, series, [.. customers.Select(c => (c.Key, names.GetValueOrDefault(c.Key, c.Key.ToString()), c.Value))]));
        var meta = new DssMetaDto(
            filter.Currency,
            new DssPeriodDto(filter.PeriodPreset, filter.From, filter.To),
            new DssComparisonDto(filter.Baseline, priorFrom, priorTo, filter.IsBudget ? baseline.BudgetFound : null),
            new DssFxDto(workspace.Fx.Rate("CHF", "EUR", filter.To), workspace.Fx.Rate("EUR", "CHF", filter.To), filter.To),
            filter.LegalEntityIds);

        return new DssOverviewDto(
            meta,
            scorecard,
            alerts,
            current.WorkingCapital!,
            new DssOperationsDto(time.BillableHours, time.NonBillableHours, stock.ValueOut, stock.UnitCostVarianceValue));
    }

    private static List<DssKpiDto> FinancialKpis(DssFilter filter, DssPeriodFigures current, DssPeriodFigures baseline, IReadOnlyList<DssMovements> series) =>
    [
        DssKpiDto.Of(Financial, "revenue", Currency, current.Revenue).Against(baseline.Revenue) with { Sparkline = [.. series.Select(m => m.Revenue)] },
        DssKpiDto.Of(Financial, "gross_margin_pct", Percent, current.GrossMarginPct).Against(baseline.GrossMarginPct) with
        {
            Sparkline = [.. series.Select(m => DssLedgerMath.Percent(m.Revenue - m.Cogs, m.Revenue))],
        },
        DssKpiDto.Of(Financial, "ebitda", Currency, current.Ebitda).Against(baseline.Ebitda) with { Sparkline = [.. series.Select(m => m.Revenue - m.Cogs - m.Opex)] },
        DssKpiDto.Of(Financial, "net_cash_flow", Currency, current.NetCashFlow).Against(filter.IsBudget ? null : baseline.NetCashFlow) with { Sparkline = [.. series.Select(m => m.Cash)] },
        DssKpiDto.Of(Financial, "cash_conversion_cycle", Days, current.WorkingCapital!.CccDays).Against(baseline.WorkingCapital?.CccDays, lowerIsBetter: true),
    ];

    private static List<DssKpiDto> CustomerKpis(
        DssPeriodFigures current,
        DssPeriodFigures baseline,
        decimal? retention,
        decimal? concentration,
        decimal? winRate,
        decimal? priorWinRate) =>
    [
        DssKpiDto.Of(Customer, "net_revenue_retention", Percent, retention),
        DssKpiDto.Of(Customer, "customer_concentration_index", Percent, concentration),
        DssKpiDto.Of(Customer, "quote_win_rate", Percent, winRate).Against(priorWinRate),
        DssKpiDto.Of(Customer, "average_dso", Days, current.WorkingCapital!.DsoDays).Against(baseline.WorkingCapital?.DsoDays, lowerIsBetter: true),
    ];

    private static List<DssKpiDto> EfficiencyKpis(DssPeriodFigures current, DssPeriodFigures baseline, DssFte? fte)
    {
        decimal? expenseRatio = current.Revenue == 0m ? null : DssLedgerMath.Percent(current.Opex, current.Revenue);
        decimal? priorRatio = baseline.Revenue == 0m ? null : DssLedgerMath.Percent(baseline.Opex, baseline.Revenue);
        decimal? perFte = fte is { Fte: > 0m } ? Math.Round(current.Revenue / fte.Fte, 2, MidpointRounding.AwayFromZero) : null;
        decimal? turnover = current.InventoryBalance > 0m
            ? Math.Round(current.Cogs * 365m / Math.Max(current.Days, 1) / current.InventoryBalance, 2, MidpointRounding.AwayFromZero)
            : null;

        return
        [
            DssKpiDto.Of(Efficiency, "operating_expense_ratio", Percent, expenseRatio).Against(priorRatio, lowerIsBetter: true),
            DssKpiDto.Of(Efficiency, "revenue_per_fte", Currency, perFte),
            DssKpiDto.Of(Efficiency, "inventory_turnover", "ratio", turnover),
            DssKpiDto.Of(Efficiency, "on_time_delivery_pct", Percent, value: null),
        ];
    }

    private static DssAlertFacts AlertFacts(
        DssFilter filter,
        DssPeriodFigures current,
        DssPeriodFigures baseline,
        IReadOnlyList<DssMovements> series,
        IReadOnlyList<(Guid Id, string Label, decimal Revenue)> customers) => new()
        {
            GrossMarginPct = current.GrossMarginPct,
            PriorGrossMarginPct = filter.IsBudget ? null : baseline.GrossMarginPct,
            DsoDays = current.WorkingCapital!.DsoDays,
            PriorDsoDays = filter.IsBudget ? null : baseline.WorkingCapital!.DsoDays,
            Customers = customers,
            BudgetLines = filter.IsBudget && baseline.BudgetFound
                ? [("cogs", baseline.Cogs, current.Cogs), ("opex", baseline.Opex, current.Opex)]
                : [],
            Series =
            [
                ("revenue", [.. series.Select(m => m.Revenue)]),
                ("ebitda", [.. series.Select(m => m.Revenue - m.Cogs - m.Opex)]),
                ("net_cash_flow", [.. series.Select(m => m.Cash)]),
            ],
        };

    private static decimal? Concentration(IReadOnlyDictionary<Guid, decimal> customers)
    {
        var total = customers.Values.Sum();
        return total > 0m ? DssLedgerMath.Percent(customers.Values.Max(), total) : null;
    }

    private static decimal? Retention(IReadOnlyDictionary<Guid, decimal> current, IReadOnlyDictionary<Guid, decimal> prior)
    {
        var basis = prior.Values.Sum();
        return basis > 0m ? DssLedgerMath.Percent(prior.Keys.Sum(id => current.GetValueOrDefault(id)), basis) : null;
    }

    private async Task<DssPeriodFigures> BudgetFiguresAsync(DssWorkspace workspace, CancellationToken cancellationToken)
    {
        var budget = await budgets.ReadAsync(workspace, cancellationToken).ConfigureAwait(false);
        return new DssPeriodFigures { Revenue = budget.Revenue, Cogs = budget.Cogs, Opex = budget.Opex, Days = workspace.Filter.Days, BudgetFound = budget.Found };
    }
}
