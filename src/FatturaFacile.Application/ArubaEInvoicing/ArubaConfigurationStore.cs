// <copyright file="ArubaConfigurationStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Finds the configuration of the company, which has at most one.</summary>
/// <param name="configurations">The configurations.</param>
public sealed class ArubaConfigurationStore(IRepository<ArubaConfiguration> configurations)
{
    /// <summary>Finds the configuration.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The configuration, or <see langword="null"/> when the company has none.</returns>
    public async Task<ArubaConfiguration?> FindAsync(CancellationToken cancellationToken) =>
        (await configurations.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).FirstOrDefault();

    /// <summary>Finds the configuration, which must exist.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The configuration.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">The company has no configuration.</exception>
    public async Task<ArubaConfiguration> RequireAsync(CancellationToken cancellationToken) =>
        await FindAsync(cancellationToken).ConfigureAwait(false) ?? throw ArubaErrors.NotConfigured();

    /// <summary>Checks that the connection is not switched off; a company without configuration is not stopped.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The configuration, or <see langword="null"/> when the company has none.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">The connection is disabled.</exception>
    public async Task<ArubaConfiguration?> FindEnabledAsync(CancellationToken cancellationToken)
    {
        var configuration = await FindAsync(cancellationToken).ConfigureAwait(false);
        return configuration is { Enabled: false } ? throw ArubaErrors.Disabled() : configuration;
    }

    /// <summary>Marks the changed connection for saving; reads of the store are untracked.</summary>
    /// <param name="configuration">The changed connection.</param>
    public void Update(ArubaConfiguration configuration) => configurations.Update(configuration);
}
