// <copyright file="IOidcTokenClient.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Sso;

/// <summary>
/// Redeems an authorization code at the token endpoint and validates the ID token (signature, issuer, audience,
/// lifetime and nonce). Implementations throw <see cref="Exceptions.BadRequestException"/> with the code
/// "sso_invalid_token" when the answer cannot be trusted and <see cref="Exceptions.UpstreamFailureException"/> when
/// the provider is unreachable.
/// </summary>
public interface IOidcTokenClient
{
    /// <summary>
    /// Exchanges the code.
    /// </summary>
    /// <param name="request">The exchange.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated identity.</returns>
    public Task<SsoIdentity> ExchangeAsync(OidcExchangeRequest request, CancellationToken cancellationToken);
}
