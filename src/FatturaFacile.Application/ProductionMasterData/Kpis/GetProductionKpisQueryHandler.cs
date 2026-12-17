// <copyright file="GetProductionKpisQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.ProductionMasterData.WorkCenters;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.Kpis;

/// <summary>Computes the KPIs from recorded data only.</summary>
/// <param name="orders">The production orders.</param>
/// <param name="operations">The order operations.</param>
/// <param name="confirmations">The confirmations.</param>
/// <param name="centers">The work centers.</param>
/// <param name="capacity">The capacity planner.</param>
/// <param name="jobCards">The jobCards.</param>
public sealed class GetProductionKpisQueryHandler(
    IRepository<ManufacturingProductionOrder> orders,
    IRepository<ProductionOrderOperation> operations,
    IRepository<ProductionOperationConfirmation> confirmations,
    IRepository<ManufacturingWorkCenter> centers,
    WorkCenterCapacityPlanner capacity,
    IRepository<ManufacturingJobCard> jobCards) : IRequestHandler<GetProductionKpisQuery, ProductionKpiDto>
{
    /// <inheritdoc/>
    public Task<ProductionKpiDto> Handle(GetProductionKpisQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static decimal Round(decimal value, int digits = 2) => Math.Round(value, digits, MidpointRounding.AwayFromZero);

    private static KpiOrdersDto Orders(IReadOnlyList<ManufacturingProductionOrder> done)
    {
        var lead = done.Where(o => o.ActualStartDate is not null)
            .Select(o => (decimal)(o.ActualEndDate!.Value - o.ActualStartDate!.Value).TotalDays)
            .ToList();
        var onTime = done.Count(o => DateOnly.FromDateTime(o.ActualEndDate!.Value) <= o.PlannedEndDate);
        return new(
            done.Count,
            lead.Count > 0 ? Round(lead.Average()) : null,
            done.Count > 0 ? Round(onTime * 100m / done.Count) : null);
    }

    private static KpiVariancesDto Variances(IReadOnlyList<ManufacturingProductionOrder> closed) => new(
        closed.Count,
        closed.Sum(o => o.MaterialVariance),
        closed.Sum(o => o.LaborVariance),
        closed.Sum(o => o.OverheadVariance),
        closed.Sum(o => o.SubcontractVariance),
        closed.Sum(o => o.VarianceTotal));

    private static KpiWorkCenterDto Inputs(
        ManufacturingWorkCenter center,
        IReadOnlyList<ProductionOperationConfirmation> posted,
        IReadOnlyDictionary<Guid, ProductionOrderOperation> lines,
        IReadOnlyDictionary<Guid, decimal> targets,
        decimal available,
        decimal openDowntime)
    {
        var run = posted.Sum(c => c.RunMinutes);
        var operating = run + posted.Sum(c => c.SetupMinutes);
        var downtime = posted.Sum(c => c.DowntimeMinutes) + openDowntime;
        var good = posted.Sum(c => c.GoodQuantity);
        var total = good + posted.Sum(c => c.ScrapQuantity);
        var ideal = posted.Sum(c =>
        {
            var line = lines[c.ProductionOrderOperationId];
            var target = targets.GetValueOrDefault(line.ProductionOrderId);
            return target > 0m ? line.PlannedRunMinutes / target * (c.GoodQuantity + c.ScrapQuantity) : 0m;
        });
        decimal? availability = operating + downtime > 0m ? operating / (operating + downtime) : null;
        decimal? performance = run > 0m && ideal > 0m ? ideal / run : null;
        decimal? quality = total > 0m ? good / total : null;
        var oee = availability * performance * quality;
        return new()
        {
            WorkCenterId = center.Id,
            WorkCenterCode = center.WorkCenterCode,
            OperatingMinutes = Round(operating),
            RunMinutes = Round(run),
            DowntimeMinutes = Round(downtime),
            IdealMinutes = Round(ideal),
            GoodUnits = good,
            TotalUnits = total,
            AvailableHours = Round(available),
            UtilizationPercent = available > 0m ? Round(operating / 60m / available * 100m) : null,
            Availability = availability is { } a ? Round(a, 4) : null,
            Performance = performance is { } p ? Round(p, 4) : null,
            Quality = quality is { } q ? Round(q, 4) : null,
            Oee = oee is { } product ? Round(product, 4) : null,
        };
    }

    private async Task<ProductionKpiDto> HandleCoreAsync(GetProductionKpisQuery request, CancellationToken cancellationToken)
    {
        var from = DateOnly.Parse(request.From!, CultureInfo.InvariantCulture);
        var to = DateOnly.Parse(request.To!, CultureInfo.InvariantCulture);
        var start = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var end = to.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var done = await orders.ListAsync(
            o => (o.Status == ManufacturingProductionOrder.Completed || o.Status == ManufacturingProductionOrder.Closed) && o.ActualEndDate >= start && o.ActualEndDate < end,
            cancellationToken).ConfigureAwait(false);
        var closed = await orders.ListAsync(
            o => o.Status == ManufacturingProductionOrder.Closed && o.ClosedAt >= start && o.ClosedAt < end,
            cancellationToken).ConfigureAwait(false);
        var posted = await confirmations.ListAsync(c => c.PostingDate >= from && c.PostingDate <= to, cancellationToken).ConfigureAwait(false);
        var lineIds = posted.Select(c => c.ProductionOrderOperationId).Distinct().ToList();
        var lines = (await operations.ListAsync(o => lineIds.Contains(o.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(o => o.Id);
        var orderIds = lines.Values.Select(l => l.ProductionOrderId).Distinct().ToList();
        var targets = (await orders.ListAsync(o => orderIds.Contains(o.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(o => o.Id, o => o.TargetQuantity);

        var wanted = Guid.TryParse(request.WorkCenterId, out var id) ? id : (Guid?)null;
        var selected = (await centers.ListAsync(c => wanted == null || c.Id == wanted, cancellationToken).ConfigureAwait(false))
            .OrderBy(c => c.WorkCenterCode, StringComparer.Ordinal)
            .ToList();
        var byCenter = posted.Where(c => lines.ContainsKey(c.ProductionOrderOperationId)).ToLookup(c => lines[c.ProductionOrderOperationId].WorkCenterId);
        var stopped = (await jobCards.ListAsync(c => c.Status == ManufacturingJobCard.Active, cancellationToken).ConfigureAwait(false)).ToLookup(c => c.WorkCenterId, c => c.DowntimeMinutes);
        var rows = new List<KpiWorkCenterDto>(selected.Count);
        foreach (var center in selected)
        {
            // ponytail: downtime of open job cards is added with the shop floor executions (T1-126).
            var days = await capacity.ListAsync(center, from, to, cancellationToken).ConfigureAwait(false);
            rows.Add(Inputs(
                center,
                [.. byCenter[center.Id]],
                lines,
                targets,
                days.Sum(d => d.AvailableHours),
                stopped[center.Id].Sum()));
        }

        var counted = wanted is null ? posted : [.. byCenter[wanted.Value]];
        var good = counted.Sum(c => c.GoodQuantity);
        var scrap = counted.Sum(c => c.ScrapQuantity);
        return new(
            from,
            to,
            Orders(done),
            new(good, scrap, good + scrap > 0m ? Round(scrap * 100m / (good + scrap)) : null),
            rows,
            Variances(closed));
    }
}
