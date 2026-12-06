// <copyright file="ITenantResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;

namespace FatturaFacile.Application.Platform.Access;

/// <summary>
/// Resolves and validates the tenant of a request (Laravel "IdentifyTenant").
/// </summary>
public interface ITenantResolver
{
    /// <summary>
    /// Resolves the tenant and the membership of the user, applying the account, membership, status, maintenance and
    /// read-only rules.
    /// </summary>
    /// <param name="request">The raw context of the request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tenant and the membership.</returns>
    public Task<(Tenant Tenant, TenantMembership Membership)> ResolveAsync(TenantContextRequest request, CancellationToken cancellationToken = default);
}
