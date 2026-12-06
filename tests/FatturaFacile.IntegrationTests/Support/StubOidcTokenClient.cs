// <copyright file="StubOidcTokenClient.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Sso;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// An identity provider token endpoint stand-in that answers the configured identity and records the exchange.
/// </summary>
public sealed class StubOidcTokenClient : IOidcTokenClient
{
    public SsoIdentity? Identity { get; set; }

    public OidcExchangeRequest? LastRequest { get; private set; }

    public Task<SsoIdentity> ExchangeAsync(OidcExchangeRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        LastRequest = request;
        return Task.FromResult(Identity ?? throw new InvalidOperationException("The stub identity is not configured."));
    }
}
