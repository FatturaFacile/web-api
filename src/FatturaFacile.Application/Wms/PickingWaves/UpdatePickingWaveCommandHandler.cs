// <copyright file="UpdatePickingWaveCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.PickingWaves;

/// <summary>Handles <see cref="UpdatePickingWaveCommand"/>.</summary>
/// <param name="guard">The guard.</param>
/// <param name="waves">The waves.</param>
/// <param name="assigner">The assigner.</param>
/// <param name="reader">The reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdatePickingWaveCommandHandler(
    PickingWaveGuard guard,
    IRepository<PickingWave> waves,
    PickingWaveAssigner assigner,
    PickingWaveReader reader,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdatePickingWaveCommand, PickingWaveDto>
{
    /// <inheritdoc />
    public Task<PickingWaveDto> Handle(UpdatePickingWaveCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PickingWaveDto> HandleCoreAsync(UpdatePickingWaveCommand command, CancellationToken cancellationToken)
    {
        var wave = await guard.LoadAsync(command.WaveId, cancellationToken).ConfigureAwait(false);
        PickingWaveGuard.Require(wave, WmsPickingWaveStatuses.Open);
        wave.Describe(command.Notes.Or(wave.Notes), command.PlannedStartAt.HasValue ? command.PlannedStartAt.Value?.ToUniversalTime() : wave.PlannedStartAt);
        if (command.AssignedUserId.HasValue)
        {
            if (command.AssignedUserId.Value is { } userId)
            {
                await guard.EnsureMemberAsync(userId, "assigned_user_id", cancellationToken).ConfigureAwait(false);
            }

            await assigner.AssignOperatorAsync(wave, command.AssignedUserId.Value, cancellationToken).ConfigureAwait(false);
        }

        waves.Update(wave);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DetailAsync(wave, cancellationToken).ConfigureAwait(false);
    }
}
