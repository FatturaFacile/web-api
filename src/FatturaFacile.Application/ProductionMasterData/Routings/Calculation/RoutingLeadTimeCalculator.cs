// <copyright file="RoutingLeadTimeCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.Routings.Calculation;

/// <summary>
/// Deterministic lead time and standard cost of a routing for a lot. The effective run time of a step is the run time per
/// unit times the lot divided by the parallel units and the efficiency; setup is a lot time. With a transfer batch below
/// the lot the next step starts once the first batch has arrived, but cannot finish before the last batch was processed.
/// </summary>
public static class RoutingLeadTimeCalculator
{
    /// <summary>Calculates the lot.</summary>
    /// <param name="routingId">The routing.</param>
    /// <param name="steps">The operations in order, at least one.</param>
    /// <param name="quantity">The lot, positive.</param>
    /// <param name="includeOverlap">Whether transfer batches overlap the steps.</param>
    /// <param name="start">The start instant.</param>
    /// <returns>The result.</returns>
    /// <exception cref="ArgumentException">There are no operations.</exception>
    public static RoutingCalculationDto Calculate(Guid routingId, IReadOnlyList<RoutingStep> steps, decimal quantity, bool includeOverlap, DateTime? start)
    {
        ArgumentNullException.ThrowIfNull(steps);
        if (steps.Count == 0)
        {
            throw new ArgumentException("A routing needs operations.", nameof(steps));
        }

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
        var times = steps.Select(s => Time.Of(s, quantity)).ToList();
        var rows = new List<RoutingStepDto>(steps.Count);
        var costs = new List<(Guid? Center, RoutingCostDto Cost)>(steps.Count);
        decimal offset = 0;
        decimal floor = 0;
        decimal total = 0;
        for (var index = 0; index < steps.Count; index++)
        {
            var (operation, center, _) = steps[index];
            var time = times[index];
            var end = Math.Max(offset + time.Duration, floor);
            var batch = includeOverlap && index + 1 < steps.Count ? TransferBatch(operation, quantity) : null;
            var cost = CostOf(steps[index], time, quantity);
            costs.Add((center.CostCenterId, cost));

            // ponytail: working calendars arrive with slice T1-123; until then instants are clock time from the start.
            rows.Add(new RoutingStepDto
            {
                OperationId = operation.Id,
                OperationSeq = operation.Sequence,
                OperationCode = operation.OperationCode,
                OperationType = operation.OperationType,
                WorkCenterId = operation.WorkCenterId,
                CostCenterId = center.CostCenterId,
                QueueMinutes = Minutes(time.Queue),
                SetupMinutes = Minutes(time.Setup),
                RunMinutes = Minutes(time.Run),
                PostOperationWaitMinutes = Minutes(time.Post),
                MoveMinutes = Minutes(time.Move),
                DurationMinutes = Minutes(time.Duration),
                StartOffsetMinutes = Minutes(offset),
                EndOffsetMinutes = Minutes(end),
                OverlapApplied = batch is not null,
                Cost = Rounded(cost),
                StartAt = start?.AddMinutes((double)offset),
                EndAt = start?.AddMinutes((double)end),
            });
            total = Math.Max(total, end);
            if (batch is { } transfer)
            {
                var next = times[index + 1];
                offset += time.Queue + time.Setup + (time.Run * transfer / quantity) + time.Post + time.Move;
                floor = end + (next.Run * transfer / quantity) + next.Post + next.Move;
            }
            else
            {
                offset = end;
                floor = 0;
            }
        }

        var serial = times.Sum(t => t.Duration);
        var calendar = start is { } from ? new RoutingCalendarDto(from, from.AddMinutes((double)total), Minutes(total)) : null;
        return new RoutingCalculationDto(
            routingId,
            Money(quantity),
            includeOverlap,
            new RoutingLeadTimeDto(Minutes(total), Minutes(serial), Minutes(serial - total), calendar),
            rows,
            Summary(costs, quantity));
    }

    private static decimal? TransferBatch(Domain.Manufacturing.ManufacturingOperation operation, decimal quantity) =>
        operation.OverlapTransferBatchQty is { } size && size > 0m && size < quantity ? size : null;

    private static decimal Minutes(decimal value) => Math.Round(value, 3, MidpointRounding.AwayFromZero);

    private static decimal Money(decimal value) => Math.Round(value, 4, MidpointRounding.AwayFromZero);

    private static RoutingCostDto CostOf(RoutingStep step, Time time, decimal quantity)
    {
        var (operation, center, materialUnitCost) = step;
        var material = materialUnitCost * quantity;
        if (operation.IsSubcontracted)
        {
            var bought = operation.SubcontractUnitCost * quantity;
            return new RoutingCostDto(0m, 0m, 0m, 0m, bought, material, bought + material);
        }

        var setup = time.Setup / 60m * center.HourlySetupCostRate;
        var machine = string.Equals(operation.OperationType, Domain.Manufacturing.ManufacturingVocabulary.InternalMachining, StringComparison.Ordinal)
            ? time.Run / 60m * center.HourlyMachineRunCostRate
            : 0m;
        var labor = time.Labor / 60m * center.HourlyCostRate * Math.Max(1, operation.RequiredOperators);
        var overhead = (time.Setup + time.Run) / 60m * center.HourlyOverheadRate;
        return new RoutingCostDto(setup, machine, labor, overhead, 0m, material, setup + machine + labor + overhead + material);
    }

    private static RoutingCostDto Rounded(RoutingCostDto cost) => new(
        Money(cost.Setup),
        Money(cost.MachineRun),
        Money(cost.DirectLabor),
        Money(cost.Overhead),
        Money(cost.Subcontracting),
        Money(cost.Material),
        Money(cost.Total));

    private static RoutingCostSummaryDto Summary(List<(Guid? Center, RoutingCostDto Cost)> costs, decimal quantity)
    {
        var total = costs.Sum(c => c.Cost.Total);
        return new RoutingCostSummaryDto
        {
            Total = Money(total),
            Unit = Money(total / quantity),
            Setup = Money(costs.Sum(c => c.Cost.Setup)),
            MachineRun = Money(costs.Sum(c => c.Cost.MachineRun)),
            DirectLabor = Money(costs.Sum(c => c.Cost.DirectLabor)),
            Overhead = Money(costs.Sum(c => c.Cost.Overhead)),
            Subcontracting = Money(costs.Sum(c => c.Cost.Subcontracting)),
            Material = Money(costs.Sum(c => c.Cost.Material)),
            ByCostCenter = [.. costs.GroupBy(c => c.Center).Select(g => new RoutingCostCenterDto(g.Key, Money(g.Sum(c => c.Cost.Total))))],
        };
    }

    private readonly record struct Time(decimal Queue, decimal Setup, decimal Run, decimal Labor, decimal Post, decimal Move)
    {
        public decimal Duration => Queue + Setup + Run + Post + Move;

        public static Time Of(RoutingStep step, decimal quantity)
        {
            var (operation, center, _) = step;
            var efficiency = center.EfficiencyRate > 0m ? center.EfficiencyRate : 100m;
            var divisor = Math.Max(1, center.ParallelCapacityUnits) * (efficiency / 100m);
            var labor = operation.LaborTimeMinutesPerUnit > 0m ? operation.LaborTimeMinutesPerUnit : operation.RunTimeMinutesPerUnit;
            return new Time(
                operation.QueueTimeMinutes > 0m ? operation.QueueTimeMinutes : center.DefaultQueueWaitMinutes,
                operation.SetupTimeMinutes,
                operation.RunTimeMinutesPerUnit * quantity / divisor,
                labor * quantity / divisor,
                operation.PostOperationWaitMinutes,
                operation.MoveTimeMinutes > 0m ? operation.MoveTimeMinutes : center.DefaultMoveTimeMinutes);
        }
    }
}
