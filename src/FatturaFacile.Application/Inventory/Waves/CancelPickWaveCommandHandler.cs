// <copyright file="CancelPickWaveCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Waves;

/// <summary>
/// Handles <see cref="CancelPickWaveCommand"/> (the legacy "OutboundController::cancelWave").
/// </summary>
/// <param name="waves">The waves.</param>
/// <param name="canceller">The wave canceller.</param>
/// <param name="reader">The DTO builder.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CancelPickWaveCommandHandler(IRepository<PickWave> waves, PickWaveCanceller canceller, PickWaveReader reader, IUnitOfWork unitOfWork)
    : IRequestHandler<CancelPickWaveCommand, PickWaveDto>
{
    /// <inheritdoc />
    public Task<PickWaveDto> Handle(CancelPickWaveCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PickWaveDto> HandleCoreAsync(CancelPickWaveCommand command, CancellationToken cancellationToken)
    {
        var wave = await waves.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(PickWave), command.Id);
        await canceller.CancelAsync(wave, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([wave], withLists: true, cancellationToken).ConfigureAwait(false))[0];
    }
}
