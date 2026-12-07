// <copyright file="MemberTenantScope.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Runs a read in the scope of another tenant (a member of a consolidation group) and puts the scope of the caller back afterwards,
/// whatever happens. The company scope is lifted while the member is read, because the companies of the active tenant do not exist in
/// the tenant of the member.
/// </summary>
/// <param name="tenants">The tenant provider.</param>
/// <param name="companies">The company scope provider.</param>
public sealed class MemberTenantScope(ITenantProvider tenants, ICompanyBranchProvider companies)
{
    /// <summary>
    /// Runs a read as another tenant.
    /// </summary>
    /// <typeparam name="T">The type of the result.</typeparam>
    /// <param name="tenantId">The tenant to read as.</param>
    /// <param name="read">The read.</param>
    /// <returns>The result of the read.</returns>
    public Task<T> RunAsAsync<T>(Guid tenantId, Func<Task<T>> read)
    {
        ArgumentNullException.ThrowIfNull(read);
        return RunAsCoreAsync(tenantId, read);
    }

    private async Task<T> RunAsCoreAsync<T>(Guid tenantId, Func<Task<T>> read)
    {
        var previousTenant = tenants.TenantId;
        var previousCompany = companies.ActiveCompanyId;
        var previousAllowed = companies.AllowedCompanyIds;
        tenants.SetTenant(tenantId);
        companies.SetCompanyScope(activeCompanyId: null, allowedCompanyIds: null);
        try
        {
            return await read().ConfigureAwait(false);
        }
        finally
        {
            tenants.SetTenant(previousTenant);
            companies.SetCompanyScope(previousCompany, previousAllowed);
        }
    }
}
