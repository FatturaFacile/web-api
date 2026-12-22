// <copyright file="PagoPaConfigStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Finds the PagoPA configurations of the company.</summary>
/// <param name="configs">The configurations.</param>
public sealed class PagoPaConfigStore(IRepository<PagoPaIntermediaryConfig> configs)
{
    private const int SlugLength = 40;
    private const string SlugAlphabet = "abcdefghijklmnopqrstuvwxyz0123456789";

    /// <summary>Generates the secret part of the address of the webhook of a new configuration.</summary>
    /// <returns>The slug.</returns>
    public static string NewSlug() => RandomNumberGenerator.GetString(SlugAlphabet, SlugLength);

    /// <summary>Gets a configuration of the company.</summary>
    /// <param name="id">The configuration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked configuration.</returns>
    public Task<PagoPaIntermediaryConfig> RequireAsync(Guid id, CancellationToken cancellationToken) => RequireCoreAsync(id, cancellationToken);

    /// <summary>Finds a configuration of the company.</summary>
    /// <param name="id">The configuration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked configuration, or <see langword="null"/> when there is none.</returns>
    public async Task<PagoPaIntermediaryConfig?> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        var config = await configs.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return config is { IsDeleted: false } ? config : null;
    }

    private async Task<PagoPaIntermediaryConfig> RequireCoreAsync(Guid id, CancellationToken cancellationToken) =>
        await FindAsync(id, cancellationToken).ConfigureAwait(false) ?? throw PagoPaErrors.ConfigNotFound();
}
