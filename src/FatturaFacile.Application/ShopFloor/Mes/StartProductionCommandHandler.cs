// <copyright file="StartProductionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Mes;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Manufacturing;
using MediatR;

namespace FatturaFacile.Application.ShopFloor.Mes;

/// <summary>Starts machining.</summary>
/// <param name="runner">The runner.</param>
/// <param name="intervals">The intervals.</param>
public sealed class StartProductionCommandHandler(
    MesPhaseRunner runner,
    MesPhaseIntervals intervals) : IRequestHandler<StartProductionCommand, MesPhaseDto>
{
    /// <inheritdoc/>
    public Task<MesPhaseDto> Handle(StartProductionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private Task<MesPhaseDto> HandleCoreAsync(StartProductionCommand request, CancellationToken cancellationToken) =>
        runner.RunAsync(request, MesAction.StartProduction, () => ApplyAsync(request, cancellationToken), cancellationToken);

    private async Task<ManufacturingMesPhase> ApplyAsync(StartProductionCommand request, CancellationToken cancellationToken)
    {
        var phase = await runner.RequireAsync(request, request.Id, MesAction.StartProduction, cancellationToken).ConfigureAwait(false);
        var mode = MesWire.TryParse(request.MachineMode.Value, out MesMachineMode sent) ? sent : MesMachineMode.Attended;
        if (phase.Status == MesPhaseStatus.Running && phase.MachineMode == mode)
        {
            throw ShopFloorErrors.SameMode(MesWire.ToWire(mode));
        }

        phase.MachineMode = mode;
        var attended = mode == MesMachineMode.Attended;
        if (attended)
        {
            await intervals.EnsureOperatorFreeAsync(phase, cancellationToken).ConfigureAwait(false);
        }

        var at = await runner.EffectiveAtAsync(request, phase, cancellationToken).ConfigureAwait(false);
        _ = await intervals.CloseAsync(phase.Id, at, cancellationToken).ConfigureAwait(false);
        await intervals.OpenAsync(phase, MesTimeCategory.Run, at, attended, reason: null, cancellationToken).ConfigureAwait(false);
        phase.Status = MesPhaseStatus.Running;
        runner.Save(phase);
        return phase;
    }
}
