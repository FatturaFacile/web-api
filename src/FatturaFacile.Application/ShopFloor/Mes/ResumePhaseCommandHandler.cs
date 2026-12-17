// <copyright file="ResumePhaseCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Manufacturing;
using MediatR;

namespace FatturaFacile.Application.ShopFloor.Mes;

/// <summary>Resumes the phase in the state it was suspended from.</summary>
/// <param name="runner">The runner.</param>
/// <param name="intervals">The intervals.</param>
public sealed class ResumePhaseCommandHandler(
    MesPhaseRunner runner,
    MesPhaseIntervals intervals) : IRequestHandler<ResumePhaseCommand, MesPhaseDto>
{
    /// <inheritdoc/>
    public Task<MesPhaseDto> Handle(ResumePhaseCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private Task<MesPhaseDto> HandleCoreAsync(ResumePhaseCommand request, CancellationToken cancellationToken) =>
        runner.RunAsync(request, MesAction.Resume, () => ApplyAsync(request, cancellationToken), cancellationToken);

    private async Task<ManufacturingMesPhase> ApplyAsync(ResumePhaseCommand request, CancellationToken cancellationToken)
    {
        var phase = await runner.RequireAsync(request, request.Id, MesAction.Resume, cancellationToken).ConfigureAwait(false);
        var target = phase.ResumeTo ?? MesPhaseStatus.Running;
        var attended = target == MesPhaseStatus.Setup || phase.MachineMode == MesMachineMode.Attended;
        if (attended)
        {
            await intervals.EnsureOperatorFreeAsync(phase, cancellationToken).ConfigureAwait(false);
        }

        var at = await runner.EffectiveAtAsync(request, phase, cancellationToken).ConfigureAwait(false);
        _ = await intervals.CloseAsync(phase.Id, at, cancellationToken).ConfigureAwait(false);
        var category = target == MesPhaseStatus.Setup ? MesTimeCategory.Setup : MesTimeCategory.Run;
        await intervals.OpenAsync(phase, category, at, attended, reason: null, cancellationToken).ConfigureAwait(false);
        phase.Status = target;
        phase.ResumeTo = null;
        runner.Save(phase);
        return phase;
    }
}
