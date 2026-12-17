// <copyright file="MesPhaseRunner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Mes;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ShopFloor.Mes;

/// <summary>The frame of every MES command: replay, optimistic version, instant of the action, receipt and answer.</summary>
/// <param name="phases">The phases.</param>
/// <param name="receipts">The receipts.</param>
/// <param name="logs">The logs.</param>
/// <param name="views">The views.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
public sealed class MesPhaseRunner(
    IRepository<ManufacturingMesPhase> phases,
    IRepository<ManufacturingMesCommandReceipt> receipts,
    IRepository<ManufacturingMesTimeLog> logs,
    MesPhaseViewFactory views,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    /// <summary>Applies a command once and answers with the phase.</summary>
    /// <param name="command">The command.</param>
    /// <param name="action">The action.</param>
    /// <param name="work">The change, which returns the phase.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The phase.</returns>
    public Task<MesPhaseDto> RunAsync(IMesCommand command, MesAction action, Func<Task<ManufacturingMesPhase>> work, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        ArgumentNullException.ThrowIfNull(work);
        return RunCoreAsync(command, MesWire.ToWire(action), work, cancellationToken);
    }

    /// <summary>Loads a phase for a change, checking the version and the status.</summary>
    /// <param name="command">The command.</param>
    /// <param name="phaseId">The phase.</param>
    /// <param name="action">The action.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The phase to change.</returns>
    public Task<ManufacturingMesPhase> RequireAsync(IMesCommand command, Guid phaseId, MesAction action, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        return RequireCoreAsync(command, phaseId, action, cancellationToken);
    }

    /// <summary>Gets the instant of the action, never in the future and not before the last event of the phase.</summary>
    /// <param name="command">The command.</param>
    /// <param name="phase">The phase, when it exists.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The instant.</returns>
    public Task<DateTime> EffectiveAtAsync(IMesCommand command, ManufacturingMesPhase? phase, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        return EffectiveAtCoreAsync(command, phase, cancellationToken);
    }

    /// <summary>Raises the version of an existing phase and marks it changed.</summary>
    /// <param name="phase">The phase.</param>
    public void Save(ManufacturingMesPhase phase)
    {
        ArgumentNullException.ThrowIfNull(phase);
        phase.Version++;
        phases.Update(phase);
    }

    private static ManufacturingMesPhase Allowed(ManufacturingMesPhase phase, MesAction action) => MesStateMachine.IsAllowed(action, phase.Status)
        ? phase
        : throw ShopFloorErrors.ActionNotAllowed(MesWire.ToWire(action), MesWire.ToWire(phase.Status));

    private async Task<ManufacturingMesPhase> RequireCoreAsync(IMesCommand command, Guid phaseId, MesAction action, CancellationToken cancellationToken)
    {
        var phase = await phases.GetByIdAsync(phaseId, cancellationToken).ConfigureAwait(false) ?? throw ShopFloorErrors.PhaseNotFound();
        var stale = command.ExpectedVersion.Value is { } expected && expected != phase.Version;
        return stale ? throw ShopFloorErrors.VersionConflict(phase.Version) : Allowed(phase, action);
    }

    private async Task<DateTime> EffectiveAtCoreAsync(IMesCommand command, ManufacturingMesPhase? phase, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var at = command.OccurredAt.Value is { } sent && sent < now ? sent : now;
        return phase is null ? at : await NotBeforeAsync(phase, at, cancellationToken).ConfigureAwait(false);
    }

    private async Task<DateTime> NotBeforeAsync(ManufacturingMesPhase phase, DateTime at, CancellationToken cancellationToken)
    {
        var phaseId = phase.Id;
        var intervals = await logs.ListAsync(l => l.PhaseId == phaseId, cancellationToken).ConfigureAwait(false);
        var bound = intervals.Select(l => l.EndedAt ?? l.StartedAt).Append(phase.TakenOverAt).Max();
        return at < bound ? throw ShopFloorErrors.BeforeLastEvent() : at;
    }

    private async Task<MesPhaseDto> RunCoreAsync(IMesCommand command, string name, Func<Task<ManufacturingMesPhase>> work, CancellationToken cancellationToken)
    {
        var key = command.IdempotencyKey.Value!;
        var earlier = await receipts.ListAsync(r => r.IdempotencyKey == key, cancellationToken).ConfigureAwait(false);
        ManufacturingMesPhase phase;
        if (earlier.Count > 0)
        {
            phase = string.Equals(earlier[0].Command, name, StringComparison.Ordinal)
                ? await phases.GetByIdAsync(earlier[0].PhaseId, cancellationToken).ConfigureAwait(false) ?? throw ShopFloorErrors.PhaseNotFound()
                : throw ShopFloorErrors.KeyReused();
        }
        else
        {
            phase = await work().ConfigureAwait(false);
            await receipts.AddAsync(new ManufacturingMesCommandReceipt { IdempotencyKey = key, Command = name, PhaseId = phase.Id }, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return (await views.ForPhasesAsync([phase], cancellationToken).ConfigureAwait(false))[0];
    }
}
