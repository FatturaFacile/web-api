// <copyright file="LiquiditySettingsReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.LiquidityPlanning;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.LiquidityPlanning.Common;

/// <summary>Reads the liquidity planning settings of the active tenant (Laravel "LiquiditySettings::current").</summary>
/// <param name="settings">The settings rows.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The active tenant.</param>
public sealed class LiquiditySettingsReader(IRepository<LiquiditySettings> settings, IRepository<Tenant> tenants, ITenantProvider tenantProvider)
{
    /// <summary>Gets the stored settings row.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The row, or null when nothing was saved yet.</returns>
    public async Task<LiquiditySettings?> StoredAsync(CancellationToken cancellationToken)
    {
        var rows = await settings.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return rows.OrderBy(r => r.CreatedAt).FirstOrDefault();
    }

    /// <summary>Gets the settings in force: the stored row, or the defaults of the country of the company when nothing was saved. The defaults are not stored.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settings.</returns>
    public async Task<LiquiditySettings> CurrentAsync(CancellationToken cancellationToken)
    {
        var stored = await StoredAsync(cancellationToken).ConfigureAwait(false);
        if (stored is not null)
        {
            return stored;
        }

        var tenant = tenantProvider.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var swiss = string.Equals(tenant?.Country, "CH", StringComparison.OrdinalIgnoreCase);
        return new LiquiditySettings { Jurisdiction = swiss ? "CH" : "IT" };
    }
}
