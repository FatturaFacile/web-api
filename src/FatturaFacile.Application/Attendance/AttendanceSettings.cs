// <copyright file="AttendanceSettings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Attendance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Attendance;

/// <summary>Reads and saves the attendance configuration of the company.</summary>
/// <param name="settings">The stored configuration.</param>
public sealed class AttendanceSettings(IRepository<AttSetting> settings)
{
    /// <summary>Reads the configuration, or the default of the company when none was saved.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The configuration; an unsaved default has no tenant.</returns>
    public async Task<AttSetting> GetAsync(CancellationToken cancellationToken)
    {
        var stored = await settings.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return stored.Count > 0 ? stored[0] : new AttSetting();
    }

    /// <summary>Tells whether the configuration was saved.</summary>
    /// <param name="setting">The configuration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True when a row exists.</returns>
    public Task<bool> ExistsAsync(AttSetting setting, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(setting);
        return settings.AnyAsync(s => s.Id == setting.Id, cancellationToken);
    }

    /// <summary>Stores a configuration.</summary>
    /// <param name="setting">The configuration.</param>
    /// <param name="exists">Whether the configuration is already stored.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task StoreAsync(AttSetting setting, bool exists, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(setting);
        return StoreCoreAsync(setting, exists, cancellationToken);
    }

    private async Task StoreCoreAsync(AttSetting setting, bool exists, CancellationToken cancellationToken)
    {
        if (exists)
        {
            settings.Update(setting);
            return;
        }

        await settings.AddAsync(setting, cancellationToken).ConfigureAwait(false);
    }
}
