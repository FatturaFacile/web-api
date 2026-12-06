// <copyright file="GrIrAccountMappingResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.GrIrClosings;

/// <summary>
/// The accounts of the GR/IR closing of a company (Laravel "GrIrAccountMappingResolver"). The accounting standard follows the
/// country of the company (CH and LI: Swiss OR / Swiss GAAP FER, IT and SM: Italian OIC, any other country: OIC). The mapping of
/// the company wins, then the default row of the standard, then the built-in defaults. The chart of accounts and the general
/// ledger are not ported, so no account is created.
/// </summary>
/// <param name="mappings">The account mappings.</param>
/// <param name="tenants">The tenants.</param>
public sealed class GrIrAccountMappingResolver(IRepository<GrIrAccountMapping> mappings, IRepository<Tenant> tenants)
{
    private const string FallbackCurrency = "EUR";

    /// <summary>
    /// Returns the accounts the company closes with.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The accounts and where they come from.</returns>
    public Task<GrIrAccountSet> ResolveAsync(Guid tenantId, CancellationToken cancellationToken) =>
        ResolveCoreAsync(tenantId, cancellationToken);

    /// <summary>
    /// Returns the accounting currency of the company.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The default currency of the tenant, "EUR" when the tenant is unknown.</returns>
    public Task<string> CurrencyAsync(Guid tenantId, CancellationToken cancellationToken) =>
        CurrencyCoreAsync(tenantId, cancellationToken);

    private async Task<string> CurrencyCoreAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        var tenant = await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false);
        return tenant?.DefaultCurrency ?? FallbackCurrency;
    }

    private async Task<GrIrAccountSet> ResolveCoreAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        var tenant = await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false);
        var standard = GrIrAccountingStandards.ForCountry(tenant?.Country);
        var rows = await mappings.ListAsync(m => m.AccountingStandard == standard && m.IsActive && (m.TenantId == tenantId || m.TenantId == null), cancellationToken).ConfigureAwait(false);
        var own = rows.FirstOrDefault(m => m.TenantId == tenantId);
        var row = own ?? rows.FirstOrDefault(m => m.TenantId is null);
        if (row is not null)
        {
            return new GrIrAccountSet(standard, row.ClearingAccountCode, row.ClearingAccountName, row.AccruedAccountCode, row.AccruedAccountName, own is not null ? GrIrAccountSet.SourceTenant : GrIrAccountSet.SourceDefault);
        }

        var (clearingCode, clearingName, accruedCode, accruedName) = GrIrAccountingStandards.DefaultAccounts(standard);
        return new GrIrAccountSet(standard, clearingCode, clearingName, accruedCode, accruedName, GrIrAccountSet.SourceConfig);
    }
}
