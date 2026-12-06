// <copyright file="SsoStartDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Sso;

/// <summary>
/// Where the browser must be sent to sign in at the identity provider.
/// </summary>
/// <param name="AuthorizationUrl">The authorization URL.</param>
public sealed record SsoStartDto(string AuthorizationUrl);
