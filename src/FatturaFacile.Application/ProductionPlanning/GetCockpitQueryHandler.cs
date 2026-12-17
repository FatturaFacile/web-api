// <copyright file="GetCockpitQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProductionMasterData.Kpis;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>Handles <see cref="GetCockpitQuery"/>.</summary>
/// <param name="orders">The orders.</param>
/// <param name="transactions">The WIP postings.</param>
/// <param name="runs">The runs.</param>
/// <param name="shortages">The shortages.</param>
/// <param name="reader">The item names.</param>
/// <param name="clock">The clock.</param>
/// <param name="sender">The mediator.</param>
public sealed class GetCockpitQueryHandler(
    IRepository<ManufacturingProductionOrder> orders,
    IRepository<ProductionWipTransaction> transactions,
    IRepository<ManufacturingMrpRun> runs,
    IRepository<ManufacturingMrpShortage> shortages,
    PlanningItemNames reader,
    IDateTimeProvider clock,
    ISender sender) : IRequestHandler<GetCockpitQuery, CockpitDto>
{
    private const int ListedShortages = 20;

    private const decimal BottleneckPercent = 85m;

    /// <inheritdoc/>
    public Task<CockpitDto> Handle(GetCockpitQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static CockpitOrdersDto Count(IReadOnlyList<ManufacturingProductionOrder> live)
    {
        // Orders carry no production strategy: one with a sales order is made to order, the others to stock.
        var open = live.Where(o => o.IsOpen).ToList();
        var made = open.Count(o => o.SalesOrderId is not null);
        var byStrategy = new Dictionary<string, int>(StringComparer.Ordinal) { ["MTO"] = made, ["MTS"] = open.Count - made, ["ATO"] = 0 };
        var byStatus = live.GroupBy(o => o.Status, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.Count(), StringComparer.Ordinal);
        return new(byStrategy, byStatus, open.Count);
    }

    private async Task<CockpitDto> HandleCoreAsync(GetCockpitQuery request, CancellationToken cancellationToken)
    {
        var days = Math.Clamp(request.WindowDays, 1, 365);
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var kpis = await sender.Send(
            new GetProductionKpisQuery(
                today.AddDays(-days).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                WorkCenterId: null),
            cancellationToken).ConfigureAwait(false);
        var live = await orders.ListAsync(
            o => o.Status != ManufacturingProductionOrder.Closed && o.Status != ManufacturingProductionOrder.Cancelled,
            cancellationToken).ConfigureAwait(false);
        var bottlenecks = kpis.WorkCenters
            .Where(c => c.UtilizationPercent >= BottleneckPercent)
            .OrderByDescending(c => c.UtilizationPercent)
            .Select(c => new CockpitBottleneckDto(c.WorkCenterId, c.WorkCenterCode, c.UtilizationPercent!.Value))
            .ToList();
        return new(
            Count(live),
            await sender.Send(new GetMachineStatesQuery(), cancellationToken).ConfigureAwait(false),
            kpis.WorkCenters,
            bottlenecks,
            await ShortagesAsync(cancellationToken).ConfigureAwait(false),
            await WipAsync([.. live.Where(o => o.IsOpen)], cancellationToken).ConfigureAwait(false),
            new(days, kpis.Orders, kpis.Quality, kpis.Variances));
    }

    private async Task<CockpitMrpDto> ShortagesAsync(CancellationToken cancellationToken)
    {
        var latest = (await runs.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).OrderByDescending(r => r.ExecutedAt).ThenByDescending(r => r.Id).FirstOrDefault();
        if (latest is null)
        {
            return new(RunId: null, 0, []);
        }

        var runId = latest.Id;
        var rows = await shortages.ListAsync(s => s.MrpRunId == runId, cancellationToken).ConfigureAwait(false);
        var listed = await reader.DescribeAsync([.. rows.OrderBy(s => s.RequiredDate).ThenBy(s => s.Id).Take(ListedShortages)], cancellationToken).ConfigureAwait(false);
        return new(runId, rows.Count, listed);
    }

    private async Task<CockpitWipDto> WipAsync(IReadOnlyList<ManufacturingProductionOrder> open, CancellationToken cancellationToken)
    {
        var ids = open.Select(o => o.Id).ToList();
        var valuation = (await transactions.ListAsync(t => ids.Contains(t.ProductionOrderId), cancellationToken).ConfigureAwait(false)).Sum(t => t.Amount);
        var standard = open.Sum(o => o.StandardCostTotal);
        return new(valuation, standard, valuation - standard);
    }
}
