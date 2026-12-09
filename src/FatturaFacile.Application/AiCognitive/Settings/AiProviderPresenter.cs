// <copyright file="AiProviderPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AiCognitive.Common;
using FatturaFacile.Domain.AiCognitive;

namespace FatturaFacile.Application.AiCognitive.Settings;

/// <summary>
/// Presents a provider setup without its secrets: the mapper copies the plain fields, the vault tells whether a key is stored and
/// which options the provider has.
/// </summary>
/// <param name="mapper">The mapper.</param>
/// <param name="vault">The credential vault.</param>
public sealed class AiProviderPresenter(IMapper mapper, AiCredentialVault vault)
{
    /// <summary>Presents a setup.</summary>
    /// <param name="config">The setup.</param>
    /// <returns>The setup without its secrets.</returns>
    public AiProviderDto Present(AiProviderConfig config)
    {
        ArgumentNullException.ThrowIfNull(config);
        var credentials = vault.Open(config.CredentialsEncrypted);
        return mapper.Map<AiProviderDto>(config) with
        {
            HasApiKey = AiCredentialVault.ApiKey(credentials) is not null,
            Extra = AiCredentialVault.Extra(credentials),
        };
    }
}
