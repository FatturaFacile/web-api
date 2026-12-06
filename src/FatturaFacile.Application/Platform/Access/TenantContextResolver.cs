// <copyright file="TenantContextResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;

namespace FatturaFacile.Application.Platform.Access;

/// <summary>
/// Default <see cref="ITenantContextResolver"/>: resolves the tenant, then the company scope, then the branch scope,
/// in the order of the Laravel tenant middleware group, and activates each on the providers.
/// </summary>
/// <param name="tenantResolver">The tenant resolver.</param>
/// <param name="companyScopeGuard">The company scope guard.</param>
/// <param name="branchScopeResolver">The branch scope resolver.</param>
/// <param name="tenantProvider">The tenant provider to activate.</param>
/// <param name="companyBranchProvider">The company and branch provider to activate.</param>
public sealed class TenantContextResolver(
    ITenantResolver tenantResolver,
    ICompanyScopeGuard companyScopeGuard,
    IBranchScopeResolver branchScopeResolver,
    ITenantProvider tenantProvider,
    ICompanyBranchProvider companyBranchProvider) : ITenantContextResolver
{
    /// <inheritdoc/>
    public Task<TenantContext> ResolveAsync(TenantContextRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ResolveCoreAsync(request, cancellationToken);
    }

    private async Task<TenantContext> ResolveCoreAsync(TenantContextRequest context, CancellationToken cancellationToken)
    {
        var (tenant, membership) = await tenantResolver.ResolveAsync(context, cancellationToken).ConfigureAwait(false);

        // The tenant is activated first: the following lookups are filtered by it.
        tenantProvider.SetTenant(tenant.Id);

        var (activeCompanyId, allowedCompanyIds) = await companyScopeGuard
            .EvaluateAsync(context.UserId, tenant.Id, context.RequestedCompanyId, cancellationToken)
            .ConfigureAwait(false);
        companyBranchProvider.SetCompanyScope(activeCompanyId, allowedCompanyIds);

        var branches = await branchScopeResolver
            .ResolveAsync(context.UserId, membership.Role, context.RequestedBranchId, cancellationToken)
            .ConfigureAwait(false);
        companyBranchProvider.SetBranchScope(branches);

        return new TenantContext(tenant, membership, activeCompanyId, branches);
    }
}
