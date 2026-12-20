// <copyright file="EbillBillerStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>Finds the biller profiles of the company.</summary>
/// <param name="billers">The biller profiles.</param>
public sealed class EbillBillerStore(IRepository<EbillBillerProfile> billers)
{
    private const int SlugLength = 40;
    private const string SlugAlphabet = "abcdefghijklmnopqrstuvwxyz0123456789";

    /// <summary>Generates the secret part of the address of the webhook of a new biller profile.</summary>
    /// <returns>The slug.</returns>
    public static string NewSlug() => RandomNumberGenerator.GetString(SlugAlphabet, SlugLength);

    /// <summary>Gets a biller profile of the company.</summary>
    /// <param name="id">The biller profile.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked biller profile.</returns>
    public Task<EbillBillerProfile> RequireAsync(Guid id, CancellationToken cancellationToken) => RequireCoreAsync(id, cancellationToken);

    /// <summary>Finds a biller profile of the company.</summary>
    /// <param name="id">The biller profile.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked biller profile, or <see langword="null"/> when there is none.</returns>
    public async Task<EbillBillerProfile?> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        var profile = await billers.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return profile is { IsDeleted: false } ? profile : null;
    }

    /// <summary>Finds the oldest active biller profile of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked biller profile, or <see langword="null"/> when there is none.</returns>
    public async Task<EbillBillerProfile?> FindDefaultAsync(CancellationToken cancellationToken)
    {
        var active = await billers.ListAsync(b => b.Active, cancellationToken).ConfigureAwait(false);
        var first = active.OrderBy(b => b.CreatedAt).ThenBy(b => b.Id).FirstOrDefault();
        return first is null ? null : await billers.GetByIdAsync(first.Id, cancellationToken).ConfigureAwait(false);
    }

    private async Task<EbillBillerProfile> RequireCoreAsync(Guid id, CancellationToken cancellationToken) =>
        await FindAsync(id, cancellationToken).ConfigureAwait(false) ?? throw HubErrors.BillerNotFound();
}
