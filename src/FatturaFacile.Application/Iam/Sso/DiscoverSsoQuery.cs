// <copyright file="DiscoverSsoQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Sso;

/// <summary>
/// Looks up the single sign-on option of an e-mail address or domain; the answer is <see langword="null"/> when none.
/// </summary>
/// <param name="Email">The e-mail address (its domain is used).</param>
/// <param name="Domain">The domain.</param>
public sealed record DiscoverSsoQuery(string? Email, string? Domain) : IQuery<SsoDiscoveryDto?>;
