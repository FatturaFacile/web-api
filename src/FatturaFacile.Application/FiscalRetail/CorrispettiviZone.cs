// <copyright file="CorrispettiviZone.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The time zone the business days of a company are counted in.</summary>
public static class CorrispettiviZone
{
    /// <summary>Gets the zone of the active company; UTC when it has none.</summary>
    /// <param name="tenants">The tenants.</param>
    /// <param name="tenantProvider">The active tenant.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The zone.</returns>
    public static Task<TimeZoneInfo> OfAsync(IRepository<Tenant> tenants, ITenantProvider tenantProvider, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(tenants);
        ArgumentNullException.ThrowIfNull(tenantProvider);
        return ReadAsync(tenants, tenantProvider, cancellationToken);
    }

    private static async Task<TimeZoneInfo> ReadAsync(IRepository<Tenant> tenants, ITenantProvider tenantProvider, CancellationToken cancellationToken)
    {
        var tenant = await tenants.GetByIdAsync(tenantProvider.TenantId ?? Guid.Empty, cancellationToken).ConfigureAwait(false);
        var name = TenantCalendar.ZoneName(tenant);
        return name is not null && TimeZoneInfo.TryFindSystemTimeZoneById(name, out var zone) ? zone : TimeZoneInfo.Utc;
    }
}
