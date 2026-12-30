// <copyright file="KpiSession.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>The caller and the company of a KPI request.</summary>
/// <param name="memberships">The memberships.</param>
/// <param name="tenants">The companies.</param>
/// <param name="tenant">The current tenant.</param>
/// <param name="user">The current user.</param>
/// <param name="scope">The company scope of the user.</param>
/// <param name="clock">The clock.</param>
public sealed class KpiSession(
    IRepository<TenantMembership> memberships,
    IRepository<Tenant> tenants,
    ITenantProvider tenant,
    ICurrentUserService user,
    ICompanyBranchProvider scope,
    IDateTimeProvider clock)
{
    /// <summary>Gets the company.</summary>
    public Guid TenantId => tenant.TenantId ?? Guid.Empty;

    /// <summary>Gets the caller.</summary>
    public Guid UserId => user.UserId ?? Guid.Empty;

    /// <summary>Gets the current instant (UTC).</summary>
    public DateTime Now => clock.UtcNow;

    /// <summary>What the caller may see.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The access.</returns>
    public async Task<KpiAccess> AccessAsync(CancellationToken cancellationToken)
    {
        var tenantId = TenantId;
        var userId = UserId;
        var rows = await memberships.ListAsync(m => m.TenantId == tenantId && m.UserId == userId && m.SuspendedAt == null, cancellationToken).ConfigureAwait(false);
        var membership = rows.Count > 0 ? rows[0] : null;
        return new KpiAccess(membership?.Role ?? string.Empty, membership?.Permissions ?? []);
    }

    /// <summary>The accounting currency of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The currency.</returns>
    public async Task<string> CurrencyAsync(CancellationToken cancellationToken)
    {
        var record = await tenants.GetByIdAsync(TenantId, cancellationToken).ConfigureAwait(false);
        return (record?.DefaultCurrency ?? "CHF").ToUpperInvariant();
    }

    /// <summary>Resolves and narrows the filter bar.</summary>
    /// <param name="input">The validated filter.</param>
    /// <param name="access">The access of the caller.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The filter.</returns>
    public Task<KpiFilter> FilterAsync(KpiFilterInput input, KpiAccess access, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(access);
        return FilterAsyncCoreAsync(input, access, cancellationToken);
    }

    private async Task<KpiFilter> FilterAsyncCoreAsync(KpiFilterInput input, KpiAccess access, CancellationToken cancellationToken)
    {
        var currency = await CurrencyAsync(cancellationToken).ConfigureAwait(false);
        return access.Restrict(KpiFilter.Resolve(input, DateOnly.FromDateTime(Now), currency), scope.AllowedCompanyIds);
    }
}
