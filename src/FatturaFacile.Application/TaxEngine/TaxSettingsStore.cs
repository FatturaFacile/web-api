// <copyright file="TaxSettingsStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxEngine;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Writes the settings row of the company with the year-to-date volumes of the ledger.</summary>
/// <param name="settings">The settings.</param>
/// <param name="tracker">The thresholds.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class TaxSettingsStore(IRepository<TaxEngineSettings> settings, TaxThresholdTracker tracker, IUnitOfWork unitOfWork)
{
    /// <summary>Applies a change to the settings, refreshes the volumes as of a day and saves; the row is created on first use.</summary>
    /// <param name="day">The day of the volumes.</param>
    /// <param name="change">The change.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved settings.</returns>
    public Task<TaxEngineSettings> SaveAsync(DateOnly day, Action<TaxEngineSettings> change, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(change);
        return SaveCoreAsync(day, change, cancellationToken);
    }

    private async Task<TaxEngineSettings> SaveCoreAsync(DateOnly day, Action<TaxEngineSettings> change, CancellationToken cancellationToken)
    {
        var stored = await settings.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var row = stored.Count > 0 ? stored[0] : await tracker.SettingsAsync(cancellationToken).ConfigureAwait(false);
        var state = await tracker.StateAsync(day, 0, 0, cancellationToken).ConfigureAwait(false);
        change(row);
        row.EuB2cVolumeEurYtd = state.EuB2cVolumeEur;
        row.ChMailOrderVolumeChfYtd = state.ChMailOrderVolumeChf;
        row.VolumeYear = day.Year;
        if (stored.Count > 0)
        {
            settings.Update(row);
        }
        else
        {
            await settings.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return row;
    }
}
