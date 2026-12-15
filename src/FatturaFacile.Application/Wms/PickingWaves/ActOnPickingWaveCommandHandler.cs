// <copyright file="ActOnPickingWaveCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.PickingWaves;

/// <summary>Handles <see cref="ActOnPickingWaveCommand"/>.</summary>
/// <param name="guard">The guard.</param>
/// <param name="waves">The waves.</param>
/// <param name="lifecycle">The life cycle.</param>
/// <param name="reader">The reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ActOnPickingWaveCommandHandler(
    PickingWaveGuard guard,
    IRepository<PickingWave> waves,
    PickingWaveLifecycle lifecycle,
    PickingWaveReader reader,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ActOnPickingWaveCommand, PickingWaveDto>
{
    /// <inheritdoc />
    public Task<PickingWaveDto> Handle(ActOnPickingWaveCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PickingWaveDto> HandleCoreAsync(ActOnPickingWaveCommand command, CancellationToken cancellationToken)
    {
        var wave = await guard.LoadAsync(command.WaveId, cancellationToken).ConfigureAwait(false);
        switch (command.Action)
        {
            case PickingWaveAction.Release:
                await lifecycle.ReleaseAsync(wave, cancellationToken).ConfigureAwait(false);
                waves.Update(wave);
                break;
            case PickingWaveAction.RecalculateRoute:
                await lifecycle.RecalculateAsync(wave, cancellationToken).ConfigureAwait(false);
                break;
            case PickingWaveAction.Cancel:
                await lifecycle.CancelAsync(wave, cancellationToken).ConfigureAwait(false);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(command), command.Action, "Unknown picking wave action.");
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DetailAsync(wave, cancellationToken).ConfigureAwait(false);
    }
}
