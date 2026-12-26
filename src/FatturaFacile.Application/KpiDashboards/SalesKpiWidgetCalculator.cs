// <copyright file="SalesKpiWidgetCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Sales.BoundedContext;

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>Sales cockpit: weighted pipeline, win rate, gross margin and the top customers and products.</summary>
/// <param name="math">The ledger sums.</param>
/// <param name="commerce">The invoices.</param>
/// <param name="operations">The opportunities.</param>
/// <param name="treasury">The exchange rates.</param>
public sealed class SalesKpiWidgetCalculator(KpiLedgerMath math, KpiCommerceData commerce, KpiOperationsData operations, KpiTreasuryData treasury) : IKpiWidgetCalculator
{
    /// <summary>The stage of a won opportunity.</summary>
    public const string Won = "closed_won";

    /// <summary>The stage of a lost opportunity.</summary>
    public const string Lost = "closed_lost";

    private const int TopRows = 10;

    private static readonly string[] RevenueTypes = [LedgerAccountTypes.Revenue];
    private static readonly string[] CogsTypes = [LedgerAccountTypes.Cogs];

    /// <inheritdoc/>
    public IReadOnlyList<string> Supports { get; } =
        [KpiCodes.WeightedPipeline, KpiCodes.WinRate, KpiCodes.GrossMargin, KpiCodes.TopCustomers, KpiCodes.TopProducts];

    /// <summary>Tells whether an opportunity is still open.</summary>
    /// <param name="stage">The kanban stage.</param>
    /// <returns><see langword="true"/> when open.</returns>
    public static bool IsOpen(string stage) => stage is not (Won or Lost);

    /// <inheritdoc/>
    public Task<decimal?> HeadlineAsync(string code, KpiFilter filter, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filter);
        return HeadlineAsyncCoreAsync(code, filter, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<KpiDataDictionary> PayloadAsync(string code, KpiWidgetContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        return PayloadAsyncCoreAsync(code, context, cancellationToken);
    }

    private async Task<IReadOnlyList<(string Stage, decimal Probability, int Count, decimal Amount, decimal Weighted)>> PipelineAsync(CancellationToken cancellationToken)
    {
        var fx = await treasury.FxAsync(cancellationToken).ConfigureAwait(false);
        var open = (await operations.OpportunitiesAsync(cancellationToken).ConfigureAwait(false)).Where(o => IsOpen(o.KanbanStage)).ToList();
        decimal Amount(SbcOpportunityForecast o) => fx.ToAccounting(o.Currency, o.GrossAmount, o.ExpectedCloseDate ?? DateOnly.MaxValue);
        return
        [
            .. open.GroupBy(o => o.KanbanStage, StringComparer.Ordinal)
                .Select(g => (
                    g.Key,
                    KpiMath.Round(g.Average(o => o.WinProbabilityPct)),
                    g.Count(),
                    KpiMath.Round(g.Sum(Amount)),
                    KpiMath.Round(g.Sum(o => Amount(o) * o.WinProbabilityPct / 100m))))
                .OrderBy(s => s.Item2)
                .ThenBy(s => s.Key, StringComparer.Ordinal),
        ];
    }

    private async Task<KpiDataDictionary> PipelinePayloadAsync(KpiWidgetContext context, CancellationToken cancellationToken)
    {
        var stages = await PipelineAsync(cancellationToken).ConfigureAwait(false);
        return new KpiDataDictionary
        {
            ["unit"] = "currency",
            ["stages"] = stages
                .Select(s => new KpiDataDictionary
                {
                    ["stage_id"] = null,
                    ["stage"] = s.Stage,
                    ["probability"] = s.Probability,
                    ["count"] = s.Count,
                    ["amount"] = context.Money(s.Amount),
                    ["weighted"] = context.Money(s.Weighted),
                })
                .ToList(),
        };
    }

    private async Task<(decimal? Rate, int Won, int Lost)> WinRateAsync(KpiFilter filter, CancellationToken cancellationToken)
    {
        var closed = (await operations.OpportunitiesAsync(cancellationToken).ConfigureAwait(false))
            .Where(o => !IsOpen(o.KanbanStage) && o.ExpectedCloseDate >= filter.From && o.ExpectedCloseDate <= filter.To)
            .ToList();
        var won = closed.Count(o => string.Equals(o.KanbanStage, Won, StringComparison.Ordinal));
        return (KpiMath.Percent(won, closed.Count), won, closed.Count - won);
    }

    private async Task<KpiDataDictionary> WinRatePayloadAsync(KpiFilter filter, CancellationToken cancellationToken)
    {
        var (rate, won, lost) = await WinRateAsync(filter, cancellationToken).ConfigureAwait(false);
        return new KpiDataDictionary { ["unit"] = "percent", ["rate"] = rate, ["won"] = won, ["lost"] = lost };
    }

    private async Task<(decimal Revenue, decimal Cogs, decimal? Margin)> MarginAsync(KpiFilter filter, CancellationToken cancellationToken)
    {
        var eliminated = await math.EliminationsAsync(filter, cancellationToken).ConfigureAwait(false);
        var revenue = await math.NetAsync(filter, RevenueTypes, filter.From, filter.To, cancellationToken, creditNatural: true).ConfigureAwait(false) - eliminated.Revenue;
        var cogs = await math.NetAsync(filter, CogsTypes, filter.From, filter.To, cancellationToken).ConfigureAwait(false) - eliminated.Cogs;
        return (KpiMath.Round(revenue), KpiMath.Round(cogs), KpiMath.Percent(revenue - cogs, revenue));
    }

    private async Task<KpiDataDictionary> MarginPayloadAsync(KpiWidgetContext context, CancellationToken cancellationToken)
    {
        var months = await math.MonthlyAsync(context.Filter, context.Filter.From, context.Filter.To, cancellationToken).ConfigureAwait(false);
        var (revenue, cogs, _) = await MarginAsync(context.Filter, cancellationToken).ConfigureAwait(false);
        return new KpiDataDictionary
        {
            ["unit"] = "percent",
            ["revenue"] = context.Money(revenue),
            ["cogs"] = context.Money(cogs),
            ["series"] = months
                .Select(m => new KpiDataDictionary { ["period"] = KpiMath.Month(m.Month), ["margin_percent"] = KpiMath.Percent(m.Revenue - m.Cogs, m.Revenue) })
                .ToList(),
        };
    }

    private async Task<List<KpiSaleLine>> LinesAsync(KpiFilter filter, CancellationToken cancellationToken) =>
        [.. (await commerce.SaleLinesAsync(cancellationToken).ConfigureAwait(false)).Where(l => l.Date >= filter.From && l.Date <= filter.To)];

    private async Task<KpiDataDictionary> TopPayloadAsync(KpiWidgetContext context, bool products, CancellationToken cancellationToken)
    {
        var lines = await LinesAsync(context.Filter, cancellationToken).ConfigureAwait(false);
        var total = lines.Sum(l => l.Revenue);
        var top = lines
            .Where(l => !products || l.ProductId != null)
            .GroupBy(l => products ? l.ProductId!.Value : l.ContactId)
            .Select(g => (Id: g.Key, Revenue: g.Sum(l => l.Revenue), Cost: g.Sum(l => l.Cost)))
            .OrderByDescending(g => g.Revenue)
            .ThenBy(g => g.Id)
            .Take(TopRows)
            .ToList();
        var ids = top.ConvertAll(t => t.Id);
        var names = products
            ? await commerce.ProductNamesAsync(ids, cancellationToken).ConfigureAwait(false)
            : (await commerce.ContactsAsync(ids, cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Key, c => c.Value.DisplayName);
        return new KpiDataDictionary
        {
            ["unit"] = "currency",
            ["dimension"] = products ? "product" : "customer",
            ["rows"] = top
                .ConvertAll(t => new KpiDataDictionary
                {
                    ["id"] = t.Id,
                    ["name"] = names.GetValueOrDefault(t.Id) ?? t.Id.ToString(),
                    ["revenue"] = context.Money(t.Revenue),
                    ["margin_percent"] = t.Revenue == 0m ? null : KpiMath.Round((t.Revenue - t.Cost) / t.Revenue * 100m),
                    ["share_percent"] = KpiMath.Percent(t.Revenue, total),
                }),
        };
    }

    private async Task<decimal?> HeadlineAsyncCoreAsync(string code, KpiFilter filter, CancellationToken cancellationToken) => code switch
    {
        KpiCodes.WeightedPipeline => KpiMath.Round((await PipelineAsync(cancellationToken).ConfigureAwait(false)).Sum(s => s.Weighted)),
        KpiCodes.WinRate => (await WinRateAsync(filter, cancellationToken).ConfigureAwait(false)).Rate,
        KpiCodes.GrossMargin => (await MarginAsync(filter, cancellationToken).ConfigureAwait(false)).Margin,
        KpiCodes.TopCustomers or KpiCodes.TopProducts => KpiMath.Round((await LinesAsync(filter, cancellationToken).ConfigureAwait(false)).Sum(l => l.Revenue)),
        _ => null,
    };

    private async Task<KpiDataDictionary> PayloadAsyncCoreAsync(string code, KpiWidgetContext context, CancellationToken cancellationToken)
    {
        return code switch
        {
            KpiCodes.WeightedPipeline => await PipelinePayloadAsync(context, cancellationToken).ConfigureAwait(false),
            KpiCodes.WinRate => await WinRatePayloadAsync(context.Filter, cancellationToken).ConfigureAwait(false),
            KpiCodes.GrossMargin => await MarginPayloadAsync(context, cancellationToken).ConfigureAwait(false),
            KpiCodes.TopCustomers => await TopPayloadAsync(context, products: false, cancellationToken).ConfigureAwait(false),
            KpiCodes.TopProducts => await TopPayloadAsync(context, products: true, cancellationToken).ConfigureAwait(false),
            _ => [],
        };
    }
}
