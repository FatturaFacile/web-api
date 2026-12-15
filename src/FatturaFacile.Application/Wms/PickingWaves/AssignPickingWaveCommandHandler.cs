// <copyright file="AssignPickingWaveCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.PickingWaves;

/// <summary>Handles <see cref="AssignPickingWaveCommand"/>.</summary>
/// <param name="guard">The guard.</param>
/// <param name="waves">The waves.</param>
/// <param name="assigner">The assigner.</param>
/// <param name="reader">The reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AssignPickingWaveCommandHandler(
    PickingWaveGuard guard,
    IRepository<PickingWave> waves,
    PickingWaveAssigner assigner,
    PickingWaveReader reader,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AssignPickingWaveCommand, PickingWaveDto>
{
    /// <inheritdoc />
    public Task<PickingWaveDto> Handle(AssignPickingWaveCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PickingWaveDto> HandleCoreAsync(AssignPickingWaveCommand command, CancellationToken cancellationToken)
    {
        var wave = await guard.LoadAsync(command.WaveId, cancellationToken).ConfigureAwait(false);
        PickingWaveGuard.Require(wave, WmsPickingWaveStatuses.Open);
        if (command.UserId is { } userId)
        {
            await guard.EnsureMemberAsync(userId, "user_id", cancellationToken).ConfigureAwait(false);
            await assigner.AssignOperatorAsync(wave, userId, cancellationToken).ConfigureAwait(false);
        }

        if (command.CartId is { } cartId)
        {
            await assigner.AssignCartAsync(wave, cartId, cancellationToken).ConfigureAwait(false);
        }

        waves.Update(wave);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DetailAsync(wave, cancellationToken).ConfigureAwait(false);
    }
}
