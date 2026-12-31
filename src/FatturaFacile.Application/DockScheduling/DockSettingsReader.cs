// <copyright file="DockSettingsReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DockScheduling;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>Reads the settings of the module, falling back to the defaults.</summary>
/// <param name="settings">The settings.</param>
public sealed class DockSettingsReader(IRepository<DockSchedulingSetting> settings)
{
    /// <summary>Reads the settings of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public async Task<DockSettingsDto> GetAsync(CancellationToken cancellationToken)
    {
        var rows = await settings.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var row = rows.Count > 0 ? rows[0] : new DockSchedulingSetting();
        return new DockSettingsDto(row.GracePeriodMinutes, row.LateArrivalToleranceMinutes, row.BookingLinkTtlHours);
    }
}
