// <copyright file="PickWaveCanceller.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Picking;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Waves;

/// <summary>
/// Cancels a released wave (the legacy "PickWaveService::cancel"): the pick lists that are not done give their stock back.
/// </summary>
/// <param name="waves">The waves.</param>
/// <param name="lists">The pick lists.</param>
/// <param name="lines">The pick lines.</param>
/// <param name="hold">The stock hold of a line.</param>
/// <param name="clock">The clock.</param>
public sealed class PickWaveCanceller(IRepository<PickWave> waves, IRepository<StockPickList> lists, IRepository<StockPickLine> lines, PickStockHold hold, IDateTimeProvider clock)
{
    private static readonly string[] ClosedStatuses = [StockPickList.Completed, StockPickList.Cancelled, StockPickList.Shipped];

    /// <summary>
    /// Cancels a wave and the pick lists of it that are not done.
    /// </summary>
    /// <param name="wave">The wave.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the wave is cancelled.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.BusinessRuleViolationException">The wave is not released.</exception>
    public Task CancelAsync(PickWave wave, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(wave);
        return CancelCoreAsync(wave, cancellationToken);
    }

    private async Task CancelCoreAsync(PickWave wave, CancellationToken cancellationToken)
    {
        if (!string.Equals(wave.Status, PickWave.Released, StringComparison.Ordinal))
        {
            throw InventoryWaveErrors.WaveNotCancellable(wave.Status);
        }

        var waveId = wave.Id;
        foreach (var list in await lists.ListAsync(l => l.PickWaveId == waveId, cancellationToken).ConfigureAwait(false))
        {
            if (ClosedStatuses.Contains(list.Status, StringComparer.Ordinal))
            {
                continue;
            }

            var listId = list.Id;
            foreach (var line in (await lines.ListAsync(l => l.StockPickListId == listId && l.Status == StockPickLine.Pending, cancellationToken).ConfigureAwait(false)).OrderBy(l => l.SequenceNumber))
            {
                if (line.StockReservationId is null)
                {
                    _ = await hold.FreeAsync(line, cancellationToken).ConfigureAwait(false);
                }

                line.Cancel();
                lines.Update(line);
            }

            list.Cancel();
            lists.Update(list);
        }

        wave.Close(PickWave.Cancelled, clock.UtcNow);
        waves.Update(wave);
    }
}
