// <copyright file="SuspendPhaseCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Mes;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Manufacturing;
using MediatR;

namespace FatturaFacile.Application.ShopFloor.Mes;

/// <summary>Suspends the phase; the time until the resume is downtime.</summary>
/// <param name="runner">The runner.</param>
/// <param name="intervals">The intervals.</param>
public sealed class SuspendPhaseCommandHandler(
    MesPhaseRunner runner,
    MesPhaseIntervals intervals) : IRequestHandler<SuspendPhaseCommand, MesPhaseDto>
{
    /// <inheritdoc/>
    public Task<MesPhaseDto> Handle(SuspendPhaseCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private Task<MesPhaseDto> HandleCoreAsync(SuspendPhaseCommand request, CancellationToken cancellationToken) =>
        runner.RunAsync(request, MesAction.Suspend, () => ApplyAsync(request, cancellationToken), cancellationToken);

    private async Task<ManufacturingMesPhase> ApplyAsync(SuspendPhaseCommand request, CancellationToken cancellationToken)
    {
        var phase = await runner.RequireAsync(request, request.Id, MesAction.Suspend, cancellationToken).ConfigureAwait(false);
        var reason = MesWire.TryParse(request.Reason.Value, out MesSuspensionReason sent) ? sent : MesSuspensionReason.Other;
        var at = await runner.EffectiveAtAsync(request, phase, cancellationToken).ConfigureAwait(false);
        _ = await intervals.CloseAsync(phase.Id, at, cancellationToken).ConfigureAwait(false);
        await intervals.OpenAsync(phase, MesTimeCategory.Suspension, at, attended: false, reason, cancellationToken).ConfigureAwait(false);
        phase.ResumeTo = phase.Status;
        phase.Status = MesPhaseStatus.Suspended;
        runner.Save(phase);
        return phase;
    }
}
