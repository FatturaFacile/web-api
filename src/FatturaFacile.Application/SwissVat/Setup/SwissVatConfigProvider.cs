// <copyright file="SwissVatConfigProvider.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissVat;

namespace FatturaFacile.Application.SwissVat.Setup;

/// <summary>
/// Finds the Swiss VAT configuration of the active tenant (Laravel "getOrDefault"): the stored row, or none when the tenant never
/// saved one.
/// </summary>
/// <param name="configs">The configuration repository.</param>
public sealed class SwissVatConfigProvider(IRepository<SwissVatConfig> configs)
{
    /// <summary>
    /// Finds the stored configuration.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The row, or <see langword="null"/> when the tenant never saved its configuration.</returns>
    public async Task<SwissVatConfig?> FindAsync(CancellationToken cancellationToken)
    {
        var rows = await configs.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return rows.OrderBy(static c => c.CreatedAt).FirstOrDefault();
    }

    /// <summary>
    /// Reads the settings in force: the stored ones, or the defaults when the tenant never saved its configuration.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settings.</returns>
    public async Task<SwissVatConfigValues> ValuesAsync(CancellationToken cancellationToken)
    {
        var config = await FindAsync(cancellationToken).ConfigureAwait(false);
        return config?.ToValues() ?? SwissVatConfigValues.Defaults;
    }
}
