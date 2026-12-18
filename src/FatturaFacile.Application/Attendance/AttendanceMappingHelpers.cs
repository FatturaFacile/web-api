// <copyright file="AttendanceMappingHelpers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.Attendance;

namespace FatturaFacile.Application.Attendance;

/// <summary>Builds the response figures that depend on more than one row.</summary>
public static class AttendanceMappingHelpers
{
    /// <summary>Formats the time of a site secret.</summary>
    /// <param name="site">The site.</param>
    /// <returns>The instant, or null.</returns>
    public static string? SecretIssued(AttGeofenceSite site)
    {
        ArgumentNullException.ThrowIfNull(site);
        return site.KioskTokenIssuedAt is { } issued ? TimeClock.FormatUtc(issued) : null;
    }
}
