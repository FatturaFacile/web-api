// <copyright file="UnavailableSamlResponseValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Saml;
using FatturaFacile.Application.Iam.Sso;

namespace FatturaFacile.Infrastructure.Iam.Sso;

/// <summary>
/// The default <see cref="ISamlResponseValidator"/>: it refuses every response (503, code
/// "saml_validation_unavailable"). Accepting an assertion without a verified XML signature check would let anybody
/// sign in as anybody, so SAML sign-in stays off until a vetted validator is registered.
/// </summary>
public sealed class UnavailableSamlResponseValidator : ISamlResponseValidator
{
    /// <summary>The error code of the refusal.</summary>
    public const string UnavailableCode = "saml_validation_unavailable";

    /// <inheritdoc/>
    public Task<SsoIdentity> ValidateAsync(SamlResponseContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        throw new ServiceUnavailableException(UnavailableCode, "SAML response validation is not available on this deployment.");
    }
}
