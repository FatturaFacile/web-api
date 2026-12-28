// <copyright file="RetailClock.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Now, and now on the calendar of the company.</summary>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="clock">The clock.</param>
public sealed class RetailClock(IRepository<Tenant> tenants, ITenantProvider tenantProvider, IDateTimeProvider clock)
{
    /// <summary>Gets the current moment.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The moment in UTC, in company time, and the zone.</returns>
    public async Task<(DateTime Utc, DateTime Local, TimeZoneInfo Zone)> NowAsync(CancellationToken cancellationToken)
    {
        var zone = await CorrispettiviZone.OfAsync(tenants, tenantProvider, cancellationToken).ConfigureAwait(false);
        var utc = clock.UtcNow;
        return (utc, TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), zone), zone);
    }
}
