// <copyright file="OpenBankingGrant.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.OpenBanking;

/// <summary>The consent a provider gives.</summary>
/// <param name="ExternalConsentId">The identifier at the provider.</param>
/// <param name="AccessToken">The access token.</param>
/// <param name="Status">The status.</param>
/// <param name="ExpiresAt">When it expires (UTC), if it does.</param>
public sealed record OpenBankingGrant(string ExternalConsentId, string AccessToken, string Status, DateTime? ExpiresAt);
