// <copyright file="OidcDiscoveryDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Sso;

/// <summary>
/// The endpoints published by an OpenID Connect issuer.
/// </summary>
/// <param name="Issuer">The issuer reported by the document.</param>
/// <param name="AuthorizationEndpoint">The authorization endpoint.</param>
/// <param name="TokenEndpoint">The token endpoint.</param>
/// <param name="JwksUri">The signing keys URI.</param>
/// <param name="EndSessionEndpoint">The end session endpoint, when published.</param>
public sealed record OidcDiscoveryDocument(string Issuer, string AuthorizationEndpoint, string TokenEndpoint, string JwksUri, string? EndSessionEndpoint);
