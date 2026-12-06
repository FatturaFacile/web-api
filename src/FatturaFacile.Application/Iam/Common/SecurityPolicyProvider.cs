// <copyright file="SecurityPolicyProvider.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Iam.Common;

/// <summary>
/// Reads the security policy of a tenant, also outside of a tenant request (password reset, sign-in).
/// </summary>
/// <param name="policies">The policy repository.</param>
/// <param name="tenantProvider">The tenant scope.</param>
public sealed class SecurityPolicyProvider(IRepository<TenantSecurityPolicy> policies, ITenantProvider tenantProvider) : ISecurityPolicyProvider
{
    /// <inheritdoc/>
    public Task<SecurityPolicyValues> ForTenantAsync(Guid? tenantId, CancellationToken cancellationToken) =>
        tenantId is null ? Task.FromResult(SecurityPolicyValues.Default) : ReadAsync(tenantId.Value, cancellationToken);

    private async Task<SecurityPolicyValues> ReadAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        using (tenantProvider.BeginGlobalScope())
        {
            var rows = await policies.ListAsync(p => p.TenantId == tenantId, cancellationToken).ConfigureAwait(false);
            return rows.Count > 0 ? rows[0].Values : SecurityPolicyValues.Default;
        }
    }
}
