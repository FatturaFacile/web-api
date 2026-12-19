// <copyright file="SignatureProviderResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ElectronicSignature;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Chooses the provider configuration an envelope runs with: the one asked for or, failing that, the default of the company.</summary>
/// <param name="configs">The provider configurations.</param>
public sealed class SignatureProviderResolver(IRepository<SignatureProviderConfig> configs)
{
    /// <summary>Finds the configuration for an envelope.</summary>
    /// <param name="requested">The configuration that was asked for, if any.</param>
    /// <param name="jurisdiction">The legal framework of the envelope.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The configuration, or <see langword="null"/> when the built-in engine runs with its own settings.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The configuration does not exist, is switched off, has no adapter here or does not cover the framework.</exception>
    public Task<SignatureProviderConfig?> ResolveAsync(Guid? requested, string jurisdiction, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(jurisdiction);
        return requested is { } id ? RequireAsync(id, jurisdiction, cancellationToken) : DefaultAsync(jurisdiction, cancellationToken);
    }

    private static void EnsureUsable(SignatureProviderConfig config, string jurisdiction)
    {
        if (!config.IsActive)
        {
            throw SignatureErrors.ProviderInactive();
        }

        if (!SignatureProviderCatalog.IsAvailable(config.Provider))
        {
            throw SignatureErrors.ProviderNotSupported(config.Provider);
        }

        if (!SignatureProviderJurisdictions.Covers(config.Jurisdiction, jurisdiction))
        {
            throw SignatureErrors.ProviderJurisdictionMismatch();
        }
    }

    private async Task<SignatureProviderConfig?> RequireAsync(Guid id, string jurisdiction, CancellationToken cancellationToken)
    {
        var config = await configs.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw SignatureErrors.ProviderNotFound();
        EnsureUsable(config, jurisdiction);
        return config;
    }

    private async Task<SignatureProviderConfig?> DefaultAsync(string jurisdiction, CancellationToken cancellationToken)
    {
        var defaults = await configs.ListAsync(c => c.IsDefault && c.IsActive && c.Provider == SignatureProviders.Native, cancellationToken).ConfigureAwait(false);
        return defaults.OrderBy(c => c.Id).FirstOrDefault(c => SignatureProviderJurisdictions.Covers(c.Jurisdiction, jurisdiction));
    }
}
