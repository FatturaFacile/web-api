// <copyright file="PickWaveCloser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Waves;

/// <summary>
/// Completes a wave once every one of its pick lists is shipped or cancelled (the legacy "PickWaveService::closeIfDone").
/// </summary>
/// <param name="waves">The waves.</param>
/// <param name="lists">The pick lists.</param>
/// <param name="clock">The clock.</param>
public sealed class PickWaveCloser(IRepository<PickWave> waves, IRepository<StockPickList> lists, IDateTimeProvider clock)
{
    private static readonly string[] DoneStatuses = [StockPickList.Shipped, StockPickList.Cancelled];

    /// <summary>
    /// Completes the wave when no pick list of it is open; nothing is saved.
    /// </summary>
    /// <param name="waveId">The wave.</param>
    /// <param name="shippedListId">The pick list that is being shipped, which counts as done although it is not saved yet.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the wave was completed.</returns>
    public async Task<bool> CloseIfDoneAsync(Guid waveId, Guid shippedListId, CancellationToken cancellationToken)
    {
        var wave = await waves.GetByIdAsync(waveId, cancellationToken).ConfigureAwait(false);
        if (wave is null || !string.Equals(wave.Status, PickWave.Released, StringComparison.Ordinal))
        {
            return false;
        }

        var open = await lists.AnyAsync(l => l.PickWaveId == waveId && l.Id != shippedListId && !DoneStatuses.Contains(l.Status), cancellationToken).ConfigureAwait(false);
        if (open)
        {
            return false;
        }

        wave.Close(PickWave.Completed, clock.UtcNow);
        waves.Update(wave);
        return true;
    }
}
