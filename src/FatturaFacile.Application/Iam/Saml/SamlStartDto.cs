// <copyright file="SamlStartDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Saml;

/// <summary>
/// Where the browser must be sent to sign in at the SAML identity provider.
/// </summary>
/// <param name="RedirectUrl">The identity provider URL carrying the authentication request.</param>
public sealed record SamlStartDto(string RedirectUrl);
