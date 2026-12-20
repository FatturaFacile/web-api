// <copyright file="OcrConfigurationStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using FatturaFacile.Domain.OcrExtraction;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>Finds the configuration of the company and creates it, with its inbound address, the first time it is needed.</summary>
/// <param name="configurations">The configurations.</param>
public sealed class OcrConfigurationStore(IRepository<OcrConfiguration> configurations)
{
    private const int TokenBytes = 16;

    /// <summary>Finds the configuration of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The configuration, or <see langword="null"/> when the company never opened it.</returns>
    public async Task<OcrConfiguration?> FindAsync(CancellationToken cancellationToken) =>
        (await configurations.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).OrderBy(c => c.Id).FirstOrDefault();

    /// <summary>Finds the configuration of the company or adds a new one with the defaults; nothing is saved.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The configuration.</returns>
    public async Task<OcrConfiguration> GetOrAddAsync(CancellationToken cancellationToken)
    {
        var existing = await FindAsync(cancellationToken).ConfigureAwait(false);
        if (existing is not null)
        {
            return existing;
        }

        var created = new OcrConfiguration { InboundEmailToken = Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(TokenBytes)) };
        await configurations.AddAsync(created, cancellationToken).ConfigureAwait(false);
        return created;
    }
}
