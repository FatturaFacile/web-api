// <copyright file="ApiKeyScopesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Integrations;

/// <summary>The scopes and the limits of the API keys.</summary>
/// <param name="Scopes">The scopes.</param>
/// <param name="RateLimitPerMinute">The limit of one key.</param>
/// <param name="TenantRateLimitPerMinute">The limit of a tenant.</param>
public sealed record ApiKeyScopesDto(IReadOnlyList<string> Scopes, int RateLimitPerMinute, int TenantRateLimitPerMinute);
