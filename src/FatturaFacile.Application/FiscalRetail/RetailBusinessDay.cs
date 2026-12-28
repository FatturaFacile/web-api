// <copyright file="RetailBusinessDay.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PointOfSale;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The business day of a cash session.</summary>
public static class RetailBusinessDay
{
    /// <summary>Gets the day the session was closed, or opened while it is open, in the zone of the tenant.</summary>
    /// <param name="session">The session.</param>
    /// <param name="zone">The zone of the tenant.</param>
    /// <returns>The day.</returns>
    public static DateOnly Of(PosSession session, TimeZoneInfo zone)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(zone);
        var moment = DateTime.SpecifyKind(session.ClosedAt ?? session.OpenedAt, DateTimeKind.Utc);
        return DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(moment, zone));
    }
}
