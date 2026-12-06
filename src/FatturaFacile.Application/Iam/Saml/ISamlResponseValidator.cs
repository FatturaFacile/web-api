// <copyright file="ISamlResponseValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Sso;

namespace FatturaFacile.Application.Iam.Saml;

/// <summary>
/// Validates a SAML response (XML signature against the trusted certificates, issuer, audience, destination,
/// conditions, InResponseTo) and extracts the identity. Implementations throw
/// <see cref="Exceptions.BadRequestException"/> with the code "saml_invalid_response" when the response cannot be
/// trusted. The default registration is UnavailableSamlResponseValidator, which refuses every response
/// until a verified implementation is registered.
/// </summary>
public interface ISamlResponseValidator
{
    /// <summary>
    /// Validates a response.
    /// </summary>
    /// <param name="context">The validation context.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated identity.</returns>
    public Task<SsoIdentity> ValidateAsync(SamlResponseContext context, CancellationToken cancellationToken);
}
