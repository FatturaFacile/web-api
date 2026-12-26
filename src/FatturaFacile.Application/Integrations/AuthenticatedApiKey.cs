// <copyright file="AuthenticatedApiKey.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Integrations;

/// <summary>A verified API key.</summary>
/// <param name="KeyId">The key.</param>
/// <param name="TenantId">The tenant of the key.</param>
/// <param name="Scopes">The scopes of the key.</param>
/// <param name="IsTenantInMaintenance">Whether the tenant refuses changes.</param>
public sealed record AuthenticatedApiKey(Guid KeyId, Guid TenantId, IReadOnlyList<string> Scopes, bool IsTenantInMaintenance);
