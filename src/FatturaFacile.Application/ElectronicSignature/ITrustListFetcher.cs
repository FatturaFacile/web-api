// <copyright file="ITrustListFetcher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Reads a trusted list (the European list of lists or the Swiss list) from its publisher.</summary>
public interface ITrustListFetcher
{
    /// <summary>Downloads a list and returns the certificates of its qualified trust services.</summary>
    /// <param name="source">The list, see <see cref="Domain.ElectronicSignature.SignatureTrustSources"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The certificates.</returns>
    /// <exception cref="Exceptions.UpstreamFailureException">The list cannot be reached, is not configured or is not a trusted list.</exception>
    public Task<IReadOnlyList<TrustListCertificate>> FetchAsync(string source, CancellationToken cancellationToken);
}
