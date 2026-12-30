// <copyright file="HealthExpenseSettingsReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HealthExpenses;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HealthExpenses;

/// <summary>Reads the settings row of the active tenant.</summary>
/// <param name="settings">The settings.</param>
public sealed class HealthExpenseSettingsReader(IRepository<HealthExpenseSetting> settings)
{
    /// <summary>Gets the stored row, if any.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The row, or null when the tenant never saved settings.</returns>
    public async Task<HealthExpenseSetting?> FindAsync(CancellationToken cancellationToken)
    {
        var rows = await settings.ListAsync(s => s.TenantId != null, cancellationToken).ConfigureAwait(false);
        return rows.Count == 0 ? null : rows[0];
    }
}
