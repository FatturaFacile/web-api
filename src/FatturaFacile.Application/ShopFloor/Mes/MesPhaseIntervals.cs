// <copyright file="MesPhaseIntervals.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ShopFloor.Mes;

/// <summary>The time intervals of the phases and the one-attended-phase rule of an operator.</summary>
/// <param name="logs">The logs.</param>
/// <param name="phases">The phases.</param>
public sealed class MesPhaseIntervals(IRepository<ManufacturingMesTimeLog> logs, IRepository<ManufacturingMesPhase> phases)
{
    /// <summary>Fails when the operator of the phase attends another one.</summary>
    /// <param name="phase">The phase.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task EnsureOperatorFreeAsync(ManufacturingMesPhase phase, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(phase);
        return EnsureOperatorFreeCoreAsync(phase, cancellationToken);
    }

    /// <summary>Ends the open interval of a phase.</summary>
    /// <param name="phaseId">The phase.</param>
    /// <param name="at">The end.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>All the intervals of the phase, with their ends.</returns>
    public async Task<IReadOnlyList<ManufacturingMesTimeLog>> CloseAsync(Guid phaseId, DateTime at, CancellationToken cancellationToken)
    {
        var all = await logs.ListAsync(l => l.PhaseId == phaseId, cancellationToken).ConfigureAwait(false);
        foreach (var log in all.Where(l => l.EndedAt is null))
        {
            log.EndedAt = at;
            logs.Update(log);
        }

        return all;
    }

    /// <summary>Starts an interval.</summary>
    /// <param name="phase">The phase.</param>
    /// <param name="category">What the time is spent on.</param>
    /// <param name="at">The start.</param>
    /// <param name="attended">Whether an operator attends it.</param>
    /// <param name="reason">The suspension reason.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task OpenAsync(ManufacturingMesPhase phase, MesTimeCategory category, DateTime at, bool attended, MesSuspensionReason? reason, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(phase);
        return logs.AddAsync(
            new ManufacturingMesTimeLog
            {
                PhaseId = phase.Id,
                OperatorId = phase.OperatorId,
                Category = category,
                MachineAttended = attended,
                SuspensionReason = reason,
                StartedAt = at,
            },
            cancellationToken);
    }

    private static bool Attends(ManufacturingMesPhase phase) =>
        phase.Status == MesPhaseStatus.Setup || (phase.Status == MesPhaseStatus.Running && phase.MachineMode == MesMachineMode.Attended);

    private async Task EnsureOperatorFreeCoreAsync(ManufacturingMesPhase phase, CancellationToken cancellationToken)
    {
        if (phase.OperatorId is not { } operatorId)
        {
            return;
        }

        var id = phase.Id;
        var others = await phases.ListAsync(p => p.OperatorId == operatorId && p.Id != id, cancellationToken).ConfigureAwait(false);
        if (others.Any(Attends))
        {
            throw ShopFloorErrors.OperatorBusy();
        }
    }
}
