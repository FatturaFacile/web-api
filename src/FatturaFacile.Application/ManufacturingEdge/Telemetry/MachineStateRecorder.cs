// <copyright file="MachineStateRecorder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ManufacturingEdge.Telemetry;

/// <summary>Stores machine state events once; the caller saves.</summary>
/// <param name="events">The state events.</param>
/// <param name="machines">The machines.</param>
/// <param name="phases">The operator board phases, to link the running operation.</param>
public sealed class MachineStateRecorder(
    IRepository<ManufacturingMachineStateEvent> events,
    IRepository<ManufacturingMachine> machines,
    IRepository<ManufacturingMesPhase> phases)
{
    /// <summary>Finds the operation of the phase open on a machine at a time.</summary>
    /// <param name="phases">The phases of the machines.</param>
    /// <param name="machineId">The machine.</param>
    /// <param name="at">The time.</param>
    /// <returns>The operation, or null.</returns>
    public static Guid? RunningOperation(IEnumerable<ManufacturingMesPhase> phases, Guid machineId, DateTime at) =>
        phases
            .Where(p => p.MachineId == machineId && p.TakenOverAt <= at && (p.ClosedAt is null || p.ClosedAt >= at))
            .OrderByDescending(p => p.TakenOverAt)
            .Select(p => (Guid?)p.ProductionOrderOperationId)
            .FirstOrDefault();

    /// <summary>Records the events, oldest first.</summary>
    /// <param name="gatewayId">The gateway.</param>
    /// <param name="samples">The events.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    public Task<StateIngestResultDto> RecordAsync(Guid gatewayId, IReadOnlyList<MachineStateSample> samples, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(samples);
        return RecordCoreAsync(gatewayId, samples, cancellationToken);
    }

    private async Task<StateIngestResultDto> RecordCoreAsync(Guid gatewayId, IReadOnlyList<MachineStateSample> samples, CancellationToken cancellationToken)
    {
        var uuids = samples.Select(s => s.EventUuid).Distinct().ToList();
        var seen = (await events.ListAsync(e => uuids.Contains(e.EventUuid), cancellationToken).ConfigureAwait(false)).Select(e => e.EventUuid).ToHashSet();
        var machineIds = samples.Select(s => s.MachineId).Distinct().ToList();
        var known = (await machines.ListAsync(m => machineIds.Contains(m.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(m => m.Id);
        var open = await phases.ListAsync(p => p.MachineId != null && machineIds.Contains(p.MachineId.Value), cancellationToken).ConfigureAwait(false);
        var accepted = 0;
        var duplicates = 0;
        var rejected = new List<Guid>();
        foreach (var sample in samples.OrderBy(s => s.OccurredAt))
        {
            if (seen.Contains(sample.EventUuid))
            {
                duplicates++;
                continue;
            }

            if (!known.TryGetValue(sample.MachineId, out var machine))
            {
                rejected.Add(sample.EventUuid);
                continue;
            }

            _ = seen.Add(sample.EventUuid);
            await events.AddAsync(
                new ManufacturingMachineStateEvent
                {
                    GatewayId = gatewayId,
                    MachineId = sample.MachineId,
                    EventUuid = sample.EventUuid,
                    State = sample.State,
                    OccurredAt = sample.OccurredAt,
                    Payload = sample.Payload,
                    ProductionOrderOperationId = RunningOperation(open, sample.MachineId, sample.OccurredAt),
                },
                cancellationToken).ConfigureAwait(false);
            if (machine.TelemetryLastSeenAt is null || sample.OccurredAt > machine.TelemetryLastSeenAt)
            {
                machine.TelemetryLastSeenAt = sample.OccurredAt;
            }

            accepted++;
        }

        return new StateIngestResultDto(accepted, duplicates, rejected);
    }
}
