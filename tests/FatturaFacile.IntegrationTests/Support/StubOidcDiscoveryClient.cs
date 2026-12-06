// <copyright file="StubOidcDiscoveryClient.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Sso;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// An identity provider discovery stand-in: issuers that contain "down" are unreachable.
/// </summary>
public sealed class StubOidcDiscoveryClient : IOidcDiscoveryClient
{
    public Task<OidcDiscoveryDocument> DiscoverAsync(string issuer, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(issuer);
        if (issuer.Contains("down", StringComparison.Ordinal))
        {
            throw new UpstreamFailureException("sso_provider_unavailable", "The identity provider could not be reached.");
        }

        var root = issuer.TrimEnd('/');
        return Task.FromResult(new OidcDiscoveryDocument(issuer, root + "/authorize", root + "/token", root + "/keys", root + "/logout"));
    }
}
