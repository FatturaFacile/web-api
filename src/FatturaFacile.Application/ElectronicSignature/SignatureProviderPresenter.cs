// <copyright file="SignatureProviderPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.ElectronicSignature;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Builds the provider configurations as the API shows them: with the names of the credentials that are set, never their values.</summary>
/// <param name="mapper">The mapper.</param>
/// <param name="vault">The credential vault.</param>
public sealed class SignatureProviderPresenter(IMapper mapper, SignatureCredentialVault vault)
{
    /// <summary>Builds a provider configuration.</summary>
    /// <param name="config">The configuration.</param>
    /// <returns>The configuration as the API shows it.</returns>
    public SignatureProviderConfigDto Map(SignatureProviderConfig config)
    {
        ArgumentNullException.ThrowIfNull(config);
        var dto = mapper.Map<SignatureProviderConfigDto>(config);
        dto.ConfiguredCredentials = SignatureCredentialVault.ConfiguredNames(vault.Open(config.CredentialsProtected));
        return dto;
    }

    /// <summary>Builds some provider configurations, the default first and then by name.</summary>
    /// <param name="configs">The configurations.</param>
    /// <returns>The configurations as the API shows them.</returns>
    public IReadOnlyList<SignatureProviderConfigDto> MapAll(IEnumerable<SignatureProviderConfig> configs)
    {
        ArgumentNullException.ThrowIfNull(configs);
        var ordered = configs.OrderByDescending(c => c.IsDefault).ThenBy(c => c.Name, StringComparer.OrdinalIgnoreCase).ThenBy(c => c.Id);
        return [.. ordered.Select(Map)];
    }
}
