// <copyright file="StartSetupCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Manufacturing;
using MediatR;

namespace FatturaFacile.Application.ShopFloor.Mes;

/// <summary>Starts the setup.</summary>
/// <param name="runner">The runner.</param>
/// <param name="intervals">The intervals.</param>
public sealed class StartSetupCommandHandler(
    MesPhaseRunner runner,
    MesPhaseIntervals intervals) : IRequestHandler<StartSetupCommand, MesPhaseDto>
{
    /// <inheritdoc/>
    public Task<MesPhaseDto> Handle(StartSetupCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private Task<MesPhaseDto> HandleCoreAsync(StartSetupCommand request, CancellationToken cancellationToken) =>
        runner.RunAsync(request, MesAction.StartSetup, () => ApplyAsync(request, cancellationToken), cancellationToken);

    private async Task<ManufacturingMesPhase> ApplyAsync(StartSetupCommand request, CancellationToken cancellationToken)
    {
        var phase = await runner.RequireAsync(request, request.Id, MesAction.StartSetup, cancellationToken).ConfigureAwait(false);
        await intervals.EnsureOperatorFreeAsync(phase, cancellationToken).ConfigureAwait(false);
        var at = await runner.EffectiveAtAsync(request, phase, cancellationToken).ConfigureAwait(false);
        await intervals.OpenAsync(phase, MesTimeCategory.Setup, at, attended: true, reason: null, cancellationToken).ConfigureAwait(false);
        phase.Status = MesPhaseStatus.Setup;
        runner.Save(phase);
        return phase;
    }
}
