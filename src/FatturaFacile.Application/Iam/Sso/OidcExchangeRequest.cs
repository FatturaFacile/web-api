// <copyright file="OidcExchangeRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Sso;

/// <summary>
/// Everything needed to redeem an authorization code and validate the resulting ID token.
/// </summary>
/// <param name="Issuer">The expected issuer.</param>
/// <param name="TokenEndpoint">The token endpoint.</param>
/// <param name="JwksUri">The signing keys URI.</param>
/// <param name="ClientId">The client identifier (also the expected audience).</param>
/// <param name="ClientSecret">The decrypted client secret.</param>
/// <param name="AuthMethod">The client authentication method.</param>
/// <param name="RedirectUri">The redirect URI used at the authorization request.</param>
/// <param name="Code">The authorization code.</param>
/// <param name="CodeVerifier">The PKCE verifier.</param>
/// <param name="ExpectedNonce">The nonce that must appear in the ID token.</param>
/// <param name="RoleClaim">The claim carrying roles or groups, when configured.</param>
public sealed record OidcExchangeRequest(
    string Issuer,
    string TokenEndpoint,
    string JwksUri,
    string ClientId,
    string ClientSecret,
    string AuthMethod,
    string RedirectUri,
    string Code,
    string? CodeVerifier,
    string ExpectedNonce,
    string? RoleClaim);
