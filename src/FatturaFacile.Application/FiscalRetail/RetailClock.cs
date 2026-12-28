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
        return (utc, Local(utc, zone), zone);
    }

    /// <summary>Gets a past moment in UTC and in the time zone of the tenant; a moment in the future counts as now.</summary>
    /// <param name="moment">The moment, or <see langword="null"/> for now.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Both readings of the moment.</returns>
    public async Task<(DateTime Utc, DateTime Local)> AtAsync(DateTimeOffset? moment, CancellationToken cancellationToken)
    {
        var (utc, local, zone) = await NowAsync(cancellationToken).ConfigureAwait(false);
        return moment is { } made && made.UtcDateTime < utc ? (made.UtcDateTime, Local(made.UtcDateTime, zone)) : (utc, local);
    }

    private static DateTime Local(DateTime utc, TimeZoneInfo zone) =>
        TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), zone);
}
