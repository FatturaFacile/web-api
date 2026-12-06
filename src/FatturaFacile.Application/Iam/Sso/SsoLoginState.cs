// <copyright file="SsoLoginState.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Sso;

/// <summary>
/// What the service remembers between the start of a single sign-on flow and the answer of the identity provider.
/// </summary>
/// <param name="Kind">The protocol: <see cref="OidcKind"/> or <see cref="SamlKind"/>.</param>
/// <param name="TenantId">The tenant that started the flow.</param>
/// <param name="Nonce">The OIDC nonce or the identifier of the SAML request.</param>
/// <param name="CodeVerifier">The PKCE verifier (OIDC only).</param>
public sealed record SsoLoginState(string Kind, Guid TenantId, string Nonce, string? CodeVerifier)
{
    /// <summary>The OpenID Connect protocol marker.</summary>
    public const string OidcKind = "oidc";

    /// <summary>The SAML protocol marker.</summary>
    public const string SamlKind = "saml";

    /// <summary>The lifetime of a flow.</summary>
    public static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(10);
}
