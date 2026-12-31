// <copyright file="TaxpayerProfiles.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxPayments;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Finds the fiscal profile of the company.</summary>
/// <param name="profiles">The profiles.</param>
public sealed class TaxpayerProfiles(IRepository<TaxpayerProfile> profiles)
{
    /// <summary>Gets the stored profile.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked profile, or <see langword="null"/> when nothing was entered yet.</returns>
    public Task<TaxpayerProfile?> FindAsync(CancellationToken cancellationToken) => FindCoreAsync(cancellationToken);

    /// <summary>Gets the profile of the company; an empty, unsaved one when nothing was entered yet.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The profile.</returns>
    public Task<TaxpayerProfile> CurrentAsync(CancellationToken cancellationToken) => CurrentCoreAsync(cancellationToken);

    private async Task<TaxpayerProfile?> FindCoreAsync(CancellationToken cancellationToken)
    {
        var rows = await profiles.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return rows.Count == 0 ? null : await profiles.GetByIdAsync(rows[0].Id, cancellationToken).ConfigureAwait(false);
    }

    private async Task<TaxpayerProfile> CurrentCoreAsync(CancellationToken cancellationToken) =>
        await FindCoreAsync(cancellationToken).ConfigureAwait(false) ?? new TaxpayerProfile();
}
