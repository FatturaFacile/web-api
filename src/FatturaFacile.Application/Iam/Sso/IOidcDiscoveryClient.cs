// <copyright file="IOidcDiscoveryClient.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Sso;

/// <summary>
/// Fetches the OpenID Connect discovery document of an issuer. Implementations throw
/// <see cref="Exceptions.UpstreamFailureException"/> when the document cannot be read or is not valid.
/// </summary>
public interface IOidcDiscoveryClient
{
    /// <summary>
    /// Discovers the endpoints of an issuer.
    /// </summary>
    /// <param name="issuer">The issuer URL.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The endpoints.</returns>
    public Task<OidcDiscoveryDocument> DiscoverAsync(string issuer, CancellationToken cancellationToken);
}
