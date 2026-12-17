// <copyright file="MesPhaseViewFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Mes;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Plm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ShopFloor.Mes;

/// <summary>Builds the board rows with a fixed number of reads, whatever the number of rows.</summary>
/// <param name="operations">The operations.</param>
/// <param name="orders">The orders.</param>
/// <param name="lines">The lines.</param>
/// <param name="items">The items.</param>
/// <param name="stockItems">The stockItems.</param>
/// <param name="revisions">The revisions.</param>
/// <param name="logs">The logs.</param>
/// <param name="declarations">The declarations.</param>
/// <param name="consumptions">The consumptions.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The reads of one view, injected.")]
public sealed class MesPhaseViewFactory(
    IRepository<ProductionOrderOperation> operations,
    IRepository<ManufacturingProductionOrder> orders,
    IRepository<ProductionOrderLine> lines,
    IRepository<ManufacturingItem> items,
    IRepository<StockItem> stockItems,
    IRepository<ItemRevision> revisions,
    IRepository<ManufacturingMesTimeLog> logs,
    IRepository<ManufacturingMesDeclaration> declarations,
    IRepository<ManufacturingMesConsumption> consumptions,
    IDateTimeProvider clock)
{
    /// <summary>Describes phases.</summary>
    /// <param name="phases">The phases.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>One row per phase, in the given order.</returns>
    public Task<IReadOnlyList<MesPhaseDto>> ForPhasesAsync(IReadOnlyList<ManufacturingMesPhase> phases, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(phases);
        return ForPhasesCoreAsync(phases, cancellationToken);
    }

    /// <summary>Describes operations nobody took over.</summary>
    /// <param name="available">The operations.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>One row per operation, in the given order.</returns>
    public Task<IReadOnlyList<MesPhaseDto>> ForOperationsAsync(IReadOnlyList<ProductionOrderOperation> available, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(available);
        return ForOperationsCoreAsync(available, cancellationToken);
    }

    private static string Quantity(decimal value) => value.ToString("0.0000", CultureInfo.InvariantCulture);

    private static string Minutes(long seconds) => Math.Round(seconds / 60m, 2, MidpointRounding.AwayFromZero).ToString("0.00", CultureInfo.InvariantCulture);

    private static List<string> Actions(MesPhaseStatus status) => [.. MesStateMachine.AllowedActions(status).Select(MesWire.ToWire)];

    private static long Seconds(ManufacturingMesTimeLog log, DateTime now) => Math.Max(0L, (long)Math.Floor(((log.EndedAt ?? now) - log.StartedAt).TotalSeconds));

    private static MesTimesDto Times(IReadOnlyList<ManufacturingMesTimeLog> intervals, DateTime now)
    {
        var summary = MesTimeCalculator.Summarize(intervals.Select(l => new MesInterval(l.Category, l.OperatorId?.ToString(), l.MachineAttended, l.StartedAt, l.EndedAt)), now);
        var worked = intervals
            .Where(l => l.Category == MesTimeCategory.Setup || (l.Category == MesTimeCategory.Run && l.MachineAttended))
            .GroupBy(l => l.OperatorId?.ToString() ?? string.Empty, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.Sum(l => Seconds(l, now)), StringComparer.Ordinal);
        var stopped = intervals
            .Where(l => l.Category == MesTimeCategory.Suspension)
            .GroupBy(l => MesWire.ToWire(l.SuspensionReason ?? MesSuspensionReason.Other), StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.Sum(l => Seconds(l, now)), StringComparer.Ordinal);
        return new()
        {
            SetupSeconds = summary.SetupSeconds,
            RunSeconds = summary.RunSeconds,
            AttendedRunSeconds = summary.AttendedRunSeconds,
            UnattendedRunSeconds = summary.UnattendedRunSeconds,
            DowntimeSeconds = summary.DowntimeSeconds,
            ManSeconds = summary.ManSeconds,
            MachineSeconds = summary.MachineSeconds,
            SetupMinutes = Minutes(summary.SetupSeconds),
            RunMinutes = Minutes(summary.RunSeconds),
            DowntimeMinutes = Minutes(summary.DowntimeSeconds),
            ManMinutes = Minutes(summary.ManSeconds),
            MachineMinutes = Minutes(summary.MachineSeconds),
            ManSecondsByOperator = worked,
            DowntimeSecondsByReason = stopped,
        };
    }

    private static MesDrawingDto? Drawing(IReadOnlyList<ItemRevision> candidates, ManufacturingProductionOrder order)
    {
        var revision = candidates
            .Where(r => r.ItemId == order.ItemId)
            .OrderBy(r => r.MbomId == order.BomId ? 0 : 1)
            .ThenByDescending(r => r.ReleasedAt)
            .ThenByDescending(r => r.CreatedAt)
            .FirstOrDefault();
        if (revision is null)
        {
            return null;
        }

        var obsolete = revision.IsObsoleteForMes;
        return new()
        {
            RevisionId = revision.Id,
            RevisionCode = revision.Revision,
            LifecycleState = revision.LifecycleState,
            IsObsolete = obsolete,
            ObsoleteWatermark = obsolete,
            WatermarkLabel = obsolete ? "SUPERATO / OBSOLETO" : null,
            TechnicalFileRef = revision.TechnicalFileRef,
            Attachments = Attachments(revision.CadDrawingPdfAndStepFileIds),
        };
    }

    private static MesPhaseDto Describe(
        ManufacturingMesPhase phase,
        MesPhaseDto row,
        List<ManufacturingMesTimeLog> phaseLogs,
        IReadOnlyList<ManufacturingMesDeclaration> declared,
        int consumptions,
        DateTime now) => row with
        {
            Id = phase.Id,
            Version = phase.Version,
            Status = MesWire.ToWire(phase.Status),
            AllowedActions = Actions(phase.Status),
            ResumeTo = phase.ResumeTo is { } target ? MesWire.ToWire(target) : null,
            MachineMode = MesWire.ToWire(phase.MachineMode),
            OperatorId = phase.OperatorId,
            MachineId = phase.MachineId,
            WorkCenterId = phase.WorkCenterId,
            OpenInterval = Open(phaseLogs.Find(l => l.EndedAt is null)),
            Times = Times(phaseLogs, now),
            Declared = new() { GoodQuantity = Quantity(declared.Sum(d => d.GoodQuantity)), ScrapQuantity = Quantity(declared.Sum(d => d.ScrapQuantity)) },
            ConsumptionsCount = consumptions,
            TakenOverAt = phase.TakenOverAt,
            ClosedAt = phase.ClosedAt,
        };

    private static MesOpenIntervalDto? Open(ManufacturingMesTimeLog? interval)
    {
        if (interval is null)
        {
            return null;
        }

        var reason = interval.SuspensionReason is { } sent ? MesWire.ToWire(sent) : null;
        return new() { Category = MesWire.ToWire(interval.Category), StartedAt = interval.StartedAt, MachineAttended = interval.MachineAttended, SuspensionReason = reason };
    }

    private static MesPhaseDto Waiting(MesPhaseDto row, Guid workCenterId, DateTime now)
    {
        var status = MesWire.ToWire(MesPhaseStatus.Available);
        var mode = MesWire.ToWire(MesMachineMode.Attended);
        return row with { Status = status, AllowedActions = Actions(MesPhaseStatus.Available), MachineMode = mode, WorkCenterId = workCenterId, Times = Times([], now) };
    }

    private static MesComponentDto Component(ProductionOrderLine line, ManufacturingItem? item, HashSet<Guid> tracked) => new()
    {
        MfgItemId = line.ItemId,
        ItemCode = item?.ItemCode,
        ItemName = item?.Name,
        RequiredQuantity = Quantity(line.RequiredQuantity),
        ConsumedQuantity = Quantity(line.ConsumedQuantity),
        LotTracked = item?.StockItemId is { } stockId && tracked.Contains(stockId),
    };

    private static JsonElement? Attachments(string? files) => string.IsNullOrWhiteSpace(files) ? null : JsonSerializer.Deserialize<JsonElement>(files);

    private static MesPhaseDto Row(ProductionOrderOperation operation, BoardContext context, DateTime now)
    {
        var order = context.Orders[operation.ProductionOrderId];
        var item = context.Items.GetValueOrDefault(order.ItemId);
        return new()
        {
            ProductionOrder = new()
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber,
                ItemCode = item?.ItemCode,
                ItemName = item?.Name,
                TargetQuantity = Quantity(order.TargetQuantity),
            },
            Operation = new()
            {
                Id = operation.Id,
                Sequence = operation.Sequence,
                Name = operation.Name,
                CompletedQuantity = Quantity(operation.CompletedQuantity),
                ScrappedQuantity = Quantity(operation.ScrappedQuantity),
            },
            EngineeringDrawing = Drawing(context.Revisions, order),
            Components = context.Components.GetValueOrDefault(order.Id) ?? [],
            ServerTime = now,
        };
    }

    private async Task<IReadOnlyList<MesPhaseDto>> ForPhasesCoreAsync(IReadOnlyList<ManufacturingMesPhase> phases, CancellationToken cancellationToken)
    {
        if (phases.Count == 0)
        {
            return [];
        }

        var now = clock.UtcNow;
        var ids = phases.Select(p => p.Id).ToList();
        var operationIds = phases.Select(p => p.ProductionOrderOperationId).ToList();
        var found = (await operations.ListAsync(o => operationIds.Contains(o.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(o => o.Id);
        var context = await ContextAsync([.. found.Values.Select(o => o.ProductionOrderId).Distinct()], cancellationToken).ConfigureAwait(false);
        var intervals = (await logs.ListAsync(l => ids.Contains(l.PhaseId), cancellationToken).ConfigureAwait(false)).ToLookup(l => l.PhaseId);
        var declared = (await declarations.ListAsync(d => ids.Contains(d.PhaseId), cancellationToken).ConfigureAwait(false)).ToLookup(d => d.PhaseId);
        var consumed = (await consumptions.ListAsync(c => ids.Contains(c.PhaseId), cancellationToken).ConfigureAwait(false)).ToLookup(c => c.PhaseId);

        var rows = new List<MesPhaseDto>(phases.Count);
        foreach (var phase in phases)
        {
            var phaseLogs = intervals[phase.Id].OrderBy(l => l.StartedAt).ToList();
            var row = Row(found[phase.ProductionOrderOperationId], context, now);
            rows.Add(Describe(phase, row, phaseLogs, declared[phase.Id].ToList(), consumed[phase.Id].Count(), now));
        }

        return rows;
    }

    private async Task<IReadOnlyList<MesPhaseDto>> ForOperationsCoreAsync(IReadOnlyList<ProductionOrderOperation> available, CancellationToken cancellationToken)
    {
        if (available.Count == 0)
        {
            return [];
        }

        var now = clock.UtcNow;
        var context = await ContextAsync([.. available.Select(o => o.ProductionOrderId).Distinct()], cancellationToken).ConfigureAwait(false);
        return [.. available.Select(operation => Waiting(Row(operation, context, now), operation.WorkCenterId, now))];
    }

    private async Task<BoardContext> ContextAsync(List<Guid> orderIds, CancellationToken cancellationToken)
    {
        var found = (await orders.ListAsync(o => orderIds.Contains(o.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(o => o.Id);
        var components = await lines.ListAsync(l => orderIds.Contains(l.ProductionOrderId), cancellationToken).ConfigureAwait(false);
        var itemIds = found.Values.Select(o => o.ItemId).Concat(components.Select(l => l.ItemId)).Distinct().ToList();
        var known = (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var stockIds = known.Values.Where(i => i.StockItemId is not null).Select(i => i.StockItemId!.Value).ToList();
        var tracked = (await stockItems.ListAsync(s => stockIds.Contains(s.Id), cancellationToken).ConfigureAwait(false))
            .Where(s => string.Equals(s.TrackingType, StockItem.TrackingLot, StringComparison.Ordinal))
            .Select(s => s.Id)
            .ToHashSet();
        var producedIds = found.Values.Select(o => o.ItemId).ToList();
        var drawings = await revisions.ListAsync(r => producedIds.Contains(r.ItemId), cancellationToken).ConfigureAwait(false);
        var byOrder = components
            .OrderBy(l => l.Id)
            .GroupBy(l => l.ProductionOrderId)
            .ToDictionary(
                g => g.Key,
                g => (IReadOnlyList<MesComponentDto>)[.. g.Select(l => Component(l, known.GetValueOrDefault(l.ItemId), tracked))]);
        return new(found, known, byOrder, drawings);
    }

    private sealed record BoardContext(
        IReadOnlyDictionary<Guid, ManufacturingProductionOrder> Orders,
        IReadOnlyDictionary<Guid, ManufacturingItem> Items,
        IReadOnlyDictionary<Guid, IReadOnlyList<MesComponentDto>> Components,
        IReadOnlyList<ItemRevision> Revisions);
}
