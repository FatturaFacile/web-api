// <copyright file="GetWaveQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.Waves;

/// <summary>
/// Handles <see cref="GetWaveQuery"/> (Laravel "WaveController::show").
/// </summary>
/// <param name="waves">The waves.</param>
/// <param name="reader">The wave presenter.</param>
public sealed class GetWaveQueryHandler(IRepository<WmsWave> waves, WaveReader reader)
    : IRequestHandler<GetWaveQuery, WaveDto>
{
    /// <inheritdoc/>
    public Task<WaveDto> Handle(GetWaveQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WaveDto> HandleCoreAsync(GetWaveQuery request, CancellationToken cancellationToken)
    {
        var wave = await waves.GetByIdAsync(request.WaveId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.WaveNotFound();
        return (await reader.PresentAsync([wave], cancellationToken).ConfigureAwait(false))[0];
    }
}
