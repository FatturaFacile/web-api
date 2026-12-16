// <copyright file="PickingTaskReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using AutoMapper;
using FatturaFacile.Application.Wms.PickingWaves;
using FatturaFacile.Application.Wms.PickingWaves.Planning;
using FatturaFacile.Application.Wms.PickingWaves.Routing;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PickingTasks;

/// <summary>Presents pick tasks and their stops.</summary>
/// <param name="waves">The waves.</param>
/// <param name="lines">The stops.</param>
/// <param name="allocations">The shares of the batch stops.</param>
/// <param name="stockItems">The stock items.</param>
/// <param name="slots">The cart compartments.</param>
/// <param name="binReader">The bin reader.</param>
/// <param name="mapper">The mapper.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "One read model per part of a task.")]
public sealed class PickingTaskReader(
    IRepository<PickingWave> waves,
    IRepository<PickingTaskLine> lines,
    IRepository<PickingTaskLineAllocation> allocations,
    IRepository<StockItem> stockItems,
    IRepository<PickingCartSlot> slots,
    PickBinReader binReader,
    IMapper mapper)
{
    /// <summary>Presents the tasks of a list, without their stops.</summary>
    /// <param name="tasks">The tasks.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Their list view.</returns>
    public Task<IReadOnlyList<PickingTaskDto>> PresentAsync(IReadOnlyList<PickingTask> tasks, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(tasks);
        return PresentCoreAsync(tasks, withLines: false, cancellationToken);
    }

    /// <summary>Presents a task with its stops.</summary>
    /// <param name="task">The task.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The task in full.</returns>
    public async Task<PickingTaskDto> DetailAsync(PickingTask task, CancellationToken cancellationToken)
        => (await PresentCoreAsync([task], withLines: true, cancellationToken).ConfigureAwait(false))[0];

    /// <summary>Presents one stop.</summary>
    /// <param name="line">The stop.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stop with its bin, item and compartment.</returns>
    [SuppressMessage("Reliability", "CA1062:Validate arguments of public methods", Justification = "Only the command handlers call it, with entities they just loaded.")]
    public async Task<PickingTaskLineDto> LineAsync(PickingTaskLine line, CancellationToken cancellationToken)
    {
        var waveId = line.PickingWaveId;
        var wave = await lines.ListAsync(l => l.PickingWaveId == waveId, cancellationToken).ConfigureAwait(false);
        var known = await ContextAsync(wave, cancellationToken).ConfigureAwait(false);
        return Present(line, known);
    }

    private static PickingTaskDto Head(IMapper mapper, PickingTask task, IReadOnlyDictionary<Guid, PickingWave> waveRows) =>
        mapper.Map<PickingTaskDto>(task) with
        {
            Wave = waveRows.TryGetValue(task.PickingWaveId, out var wave) ? new PickingTaskWaveDto(wave.Id, wave.WaveNumber, wave.Strategy, wave.Status) : null,
        };

    private PickingTaskLineDto Present(PickingTaskLine line, TaskContext context)
    {
        var item = context.Items.GetValueOrDefault(line.StockItemId);
        var bin = context.Bins.GetValueOrDefault(line.SourceBinId);
        var slot = line.TargetCartSlotId is { } slotId ? context.Slots.GetValueOrDefault(slotId) : null;
        return mapper.Map<PickingTaskLineDto>(line) with
        {
            Location = context.Floor.TryGetValue(line.SourceBinId, out var point) && bin is not null
                ? new PickingWaveLocationDto(bin.Id, bin.Code, bin.Barcode, bin.ZoneCode, bin.Aisle, point.X, point.Y, point.Z)
                : null,
            Bin = bin is null ? null : new PickingTaskBinDto(bin.Id, bin.Code, bin.Barcode),
            Item = item is null ? null : new PickingTaskItemDto(item.Id, item.Sku, item.Name, item.BarcodeEan13 ?? item.BarcodeCustom),
            TargetSlot = slot is null ? null : new PickingTaskSlotDto(slot.Id, slot.SlotCode, slot.Barcode),
            Allocations =
            [
                .. context.Shares[line.Id].OrderBy(a => a.Id).Select(a =>
                    new PickingTaskAllocationDto(a.Id, a.SalesOrderId, a.SalesOrderItemId, a.PickingWaveOrderId, a.TargetCartSlotId, a.Quantity, a.QuantityPicked)),
            ],
        };
    }

    private async Task<IReadOnlyList<PickingTaskDto>> PresentCoreAsync(IReadOnlyList<PickingTask> tasks, bool withLines, CancellationToken cancellationToken)
    {
        var waveIds = tasks.Select(t => t.PickingWaveId).Distinct().ToList();
        var waveRows = (await waves.ListAsync(w => waveIds.Contains(w.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(w => w.Id);
        if (!withLines)
        {
            return [.. tasks.Select(t => Head(mapper, t, waveRows))];
        }

        var presented = new List<PickingTaskDto>(tasks.Count);
        foreach (var task in tasks)
        {
            var waveId = task.PickingWaveId;
            var stops = await lines.ListAsync(l => l.PickingWaveId == waveId, cancellationToken).ConfigureAwait(false);
            var context = await ContextAsync(stops, cancellationToken).ConfigureAwait(false);
            presented.Add(Head(mapper, task, waveRows) with
            {
                Lines = [.. stops.Where(l => l.PickingTaskId == task.Id).OrderBy(l => l.RouteSequence).Select(l => Present(l, context))],
            });
        }

        return presented;
    }

    private async Task<TaskContext> ContextAsync(IReadOnlyList<PickingTaskLine> stops, CancellationToken cancellationToken)
    {
        var stopIds = stops.Select(l => l.Id).ToList();
        var shares = (await allocations.ListAsync(a => stopIds.Contains(a.PickingTaskLineId), cancellationToken).ConfigureAwait(false)).ToLookup(a => a.PickingTaskLineId);
        var itemIds = stops.Select(l => l.StockItemId).Distinct().ToList();
        var items = (await stockItems.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var slotIds = stops.Select(l => l.TargetCartSlotId).Concat(shares.SelectMany(g => g).Select(a => a.TargetCartSlotId)).OfType<Guid>().Distinct().ToList();
        var slotRows = (await slots.ListAsync(s => slotIds.Contains(s.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(s => s.Id);
        var bins = await binReader.ReadAsync([.. stops.Select(l => l.SourceBinId)], cancellationToken).ConfigureAwait(false);
        var floor = bins.Count == 0 ? [] : PickPlanBuilder.Floor([.. bins.Values.OrderBy(b => b.Code, StringComparer.Ordinal)]).ToDictionary(p => p.Key, p => p.Value);
        return new TaskContext(shares, items, slotRows, bins, floor);
    }

    private sealed record TaskContext(
        ILookup<Guid, PickingTaskLineAllocation> Shares,
        IReadOnlyDictionary<Guid, StockItem> Items,
        IReadOnlyDictionary<Guid, PickingCartSlot> Slots,
        IReadOnlyDictionary<Guid, PickBin> Bins,
        IReadOnlyDictionary<Guid, RoutePoint> Floor);
}
