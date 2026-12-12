// <copyright file="ActOnWaveCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.Waves;

/// <summary>
/// Handles <see cref="ActOnWaveCommand"/> (Laravel "WaveService::release", "complete" and "cancel"): a planned wave is released, a released
/// wave is completed once every task is closed, and a wave is cancelled before any work started, which frees its tasks.
/// </summary>
/// <param name="waves">The waves.</param>
/// <param name="tasks">The WMS tasks.</param>
/// <param name="reader">The wave presenter.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ActOnWaveCommandHandler(IRepository<WmsWave> waves, IRepository<WmsTask> tasks, WaveReader reader, IDateTimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<ActOnWaveCommand, WaveDto>
{
    /// <inheritdoc/>
    public Task<WaveDto> Handle(ActOnWaveCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Require(WmsWave wave, string status)
    {
        if (!string.Equals(wave.Status, status, StringComparison.Ordinal))
        {
            throw WmsErrors.WaveInvalidTransition(wave.Status);
        }
    }

    private async Task<WaveDto> HandleCoreAsync(ActOnWaveCommand command, CancellationToken cancellationToken)
    {
        var wave = await waves.GetByIdAsync(command.WaveId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.WaveNotFound();
        switch (command.Action)
        {
            case WaveAction.Release:
                Require(wave, WmsWaveStatuses.Planned);
                wave.Release(clock.UtcNow);
                break;
            case WaveAction.Complete:
                await CompleteAsync(wave, cancellationToken).ConfigureAwait(false);
                break;
            case WaveAction.Cancel:
                await CancelAsync(wave, cancellationToken).ConfigureAwait(false);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(command), command.Action, "Unknown wave action.");
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([wave], cancellationToken).ConfigureAwait(false))[0];
    }

    private async Task CompleteAsync(WmsWave wave, CancellationToken cancellationToken)
    {
        Require(wave, WmsWaveStatuses.Released);
        var waveId = wave.Id;
        var closed = WmsTaskStatuses.Closed.ToArray();
        var open = await tasks.CountAsync(t => t.WaveId == waveId && !closed.Contains(t.Status), cancellationToken).ConfigureAwait(false);
        if (open > 0)
        {
            throw WmsErrors.WaveTasksOpen(open);
        }

        wave.Complete(clock.UtcNow);
    }

    private async Task CancelAsync(WmsWave wave, CancellationToken cancellationToken)
    {
        if (!WmsWaveStatuses.Open.Contains(wave.Status, StringComparer.Ordinal))
        {
            throw WmsErrors.WaveInvalidTransition(wave.Status);
        }

        var waveId = wave.Id;
        var started = WmsTaskStatuses.Started.ToArray();
        if (await tasks.AnyAsync(t => t.WaveId == waveId && started.Contains(t.Status), cancellationToken).ConfigureAwait(false))
        {
            throw WmsErrors.WaveWorkStarted();
        }

        foreach (var task in await tasks.ListAsync(t => t.WaveId == waveId, cancellationToken).ConfigureAwait(false))
        {
            task.LeaveWave();
            tasks.Update(task);
        }

        wave.Cancel();
    }
}
