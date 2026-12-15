// <copyright file="GetPickingWaveQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Wms.PickingWaves;

/// <summary>Handles <see cref="GetPickingWaveQuery"/>.</summary>
/// <param name="guard">The guard.</param>
/// <param name="reader">The reader.</param>
public sealed class GetPickingWaveQueryHandler(PickingWaveGuard guard, PickingWaveReader reader) : IRequestHandler<GetPickingWaveQuery, PickingWaveDto>
{
    /// <inheritdoc />
    public Task<PickingWaveDto> Handle(GetPickingWaveQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PickingWaveDto> HandleCoreAsync(GetPickingWaveQuery request, CancellationToken cancellationToken)
    {
        var wave = await guard.LoadAsync(request.WaveId, cancellationToken).ConfigureAwait(false);
        return await reader.DetailAsync(wave, cancellationToken).ConfigureAwait(false);
    }
}
