// <copyright file="PreservationConfigurationStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DigitalPreservation;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Finds the digital preservation configuration of the company.</summary>
/// <param name="configurations">The configurations.</param>
public sealed class PreservationConfigurationStore(IRepository<PreservationConfiguration> configurations)
{
    /// <summary>Finds the configuration of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The row, or <see langword="null"/> when the company never saved the configuration.</returns>
    public Task<PreservationConfiguration?> FindAsync(CancellationToken cancellationToken) => FindCoreAsync(cancellationToken);

    private async Task<PreservationConfiguration?> FindCoreAsync(CancellationToken cancellationToken)
    {
        var rows = await configurations.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return rows.OrderBy(r => r.CreatedAt).ThenBy(r => r.Id).FirstOrDefault();
    }
}
