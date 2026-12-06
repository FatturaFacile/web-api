// <copyright file="ISecurityPolicyProvider.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Iam;

namespace FatturaFacile.Application.Iam.Common;

/// <summary>
/// Resolves the security policy that applies to a tenant.
/// </summary>
public interface ISecurityPolicyProvider
{
    /// <summary>
    /// Gets the policy of a tenant; the default policy when the tenant never saved one or no tenant is given.
    /// </summary>
    /// <param name="tenantId">The tenant, or <see langword="null"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The policy.</returns>
    public Task<SecurityPolicyValues> ForTenantAsync(Guid? tenantId, CancellationToken cancellationToken);
}
