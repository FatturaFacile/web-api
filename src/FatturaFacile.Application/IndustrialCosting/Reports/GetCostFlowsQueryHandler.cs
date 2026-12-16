// <copyright file="GetCostFlowsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.IndustrialCosting.Abc;
using FatturaFacile.Application.IndustrialCosting.Runs;
using FatturaFacile.Domain.IndustrialCosting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.IndustrialCosting.Reports;

/// <summary>Handles <see cref="GetCostFlowsQuery"/>: primary costs, centers, secondary allocation, activity pools, products and margin.</summary>
/// <param name="finder">The run finder.</param>
/// <param name="presenter">The presenter of the run.</param>
/// <param name="pools">The activity pools.</param>
/// <param name="calculations">The activity based calculations.</param>
/// <param name="executor">The query executor.</param>
public sealed class GetCostFlowsQueryHandler(
    ReportRunFinder finder,
    AllocationRunPresenter presenter,
    IRepository<AbcActivityPool> pools,
    IRepository<AbcProductCostCalculation> calculations,
    IQueryExecutor executor)
    : IRequestHandler<GetCostFlowsQuery, CostFlowDto>
{
    private const int MaxProducts = 50;
    private const string Payables = "primary:payables";
    private const string Imputed = "primary:imputed";
    private const string Margin = "margin";

    /// <inheritdoc/>
    public Task<CostFlowDto> Handle(GetCostFlowsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void AddCenters(CostFlowGraph graph, AllocationRunDto view)
    {
        graph.Node(Payables, "primary", "payables");
        graph.Node(Imputed, "primary", "imputed");
        var byCode = new Dictionary<string, Guid>(StringComparer.Ordinal);
        foreach (var result in view.Results!)
        {
            var center = result.CostCenter!;
            byCode[center.Code] = result.CostCenterId;
            var node = $"center:{result.CostCenterId}";
            graph.Node(node, "center", center.Code + " · " + center.Name);
            graph.Link(Payables, node, result.PrimaryFixedCosts + result.PrimaryVariableCosts);
            graph.Link(Imputed, node, result.KalkulatorischeCosts);
        }

        foreach (var transfer in view.StepDownAllocations?.Transfers ?? [])
        {
            if (byCode.TryGetValue(transfer.From, out var from) && byCode.TryGetValue(transfer.To, out var to))
            {
                graph.Link($"center:{from}", $"center:{to}", transfer.Amount);
            }
        }
    }

    private async Task<CostFlowDto> HandleCoreAsync(GetCostFlowsQuery request, CancellationToken cancellationToken)
    {
        var run = await finder.FindAsync(request.RunId, request.Year, request.Month, cancellationToken).ConfigureAwait(false);
        var view = await presenter.PresentAsync(run, cancellationToken).ConfigureAwait(false);
        var graph = new CostFlowGraph();
        AddCenters(graph, view);

        var activityPools = await pools.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        foreach (var pool in activityPools.OrderBy(p => p.Code, StringComparer.Ordinal))
        {
            graph.Node($"pool:{pool.Id}", "pool", pool.Code + " · " + pool.Name);
            if (pool.CostCenterId is { } center && graph.Has($"center:{center}"))
            {
                graph.Link($"center:{center}", $"pool:{pool.Id}", pool.TotalActivityCost);
            }
        }

        await AddProductsAsync(graph, run.Id, activityPools, cancellationToken).ConfigureAwait(false);
        return graph.Build(run.Id);
    }

    private async Task AddProductsAsync(CostFlowGraph graph, Guid runId, IReadOnlyList<AbcActivityPool> activityPools, CancellationToken cancellationToken)
    {
        var latest = calculations.Query()
            .Where(c => c.RunId == runId || c.RunId == null)
            .OrderByDescending(c => c.Id)
            .Take(MaxProducts);
        var poolIds = activityPools.ToLookup(p => p.Code, p => p.Id, StringComparer.Ordinal);
        foreach (var calculation in await executor.ToListAsync(latest, cancellationToken).ConfigureAwait(false))
        {
            var product = $"product:{calculation.ProductId ?? calculation.Id}";
            graph.Node(product, "product", calculation.LotNumber ?? (calculation.ProductId ?? calculation.Id).ToString());
            foreach (var activity in RunJson.ReadList<AbcActivityCostDto>(calculation.IndirectActivitiesJson))
            {
                foreach (var poolId in poolIds[activity.Pool].Take(1))
                {
                    graph.Link($"pool:{poolId}", product, activity.Cost);
                }
            }

            if (calculation.ContributionMargin3 > 0m)
            {
                graph.Node(Margin, Margin, Margin);
                graph.Link(product, Margin, calculation.ContributionMargin3);
            }
        }
    }
}
