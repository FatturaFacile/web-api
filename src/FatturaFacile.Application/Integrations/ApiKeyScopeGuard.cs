// <copyright file="ApiKeyScopeGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Integrations;

namespace FatturaFacile.Application.Integrations;

/// <summary>Checks that the caller holds the access a scope stands for: a key can never do more than its creator.</summary>
/// <param name="gate">The module access gate.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="tenants">The tenant.</param>
public sealed class ApiKeyScopeGuard(IModuleAccessGate gate, ICurrentUserService currentUser, ITenantProvider tenants)
{
    /// <summary>Determines whether the caller holds a scope.</summary>
    /// <param name="scope">The scope.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the scope is known and held.</returns>
    public async Task<bool> HoldsAsync(string? scope, CancellationToken cancellationToken) =>
        ApiKeyScopes.Resolve(scope) is { } bound
        && await gate.AllowsAsync(currentUser.UserId, tenants.TenantId, bound.Module, bound.Access, cancellationToken).ConfigureAwait(false);
}
