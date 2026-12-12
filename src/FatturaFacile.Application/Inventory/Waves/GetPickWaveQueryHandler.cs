// <copyright file="GetPickWaveQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Waves;

/// <summary>
/// Handles <see cref="GetPickWaveQuery"/> (the legacy "OutboundController::showWave").
/// </summary>
/// <param name="waves">The waves.</param>
/// <param name="reader">The DTO builder.</param>
public sealed class GetPickWaveQueryHandler(IRepository<PickWave> waves, PickWaveReader reader) : IRequestHandler<GetPickWaveQuery, PickWaveDto>
{
    /// <inheritdoc />
    public Task<PickWaveDto> Handle(GetPickWaveQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PickWaveDto> HandleCoreAsync(GetPickWaveQuery query, CancellationToken cancellationToken)
    {
        var wave = await waves.GetByIdAsync(query.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(PickWave), query.Id);
        return (await reader.PresentAsync([wave], withLists: true, cancellationToken).ConfigureAwait(false))[0];
    }
}
