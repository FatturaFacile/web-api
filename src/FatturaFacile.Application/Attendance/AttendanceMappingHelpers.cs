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

    /// <summary>Formats a local day.</summary>
    /// <param name="value">The day.</param>
    /// <returns>The day as yyyy-MM-dd.</returns>
    public static string Day(DateOnly value) => value.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);

    /// <summary>Formats an instant in UTC.</summary>
    /// <param name="utc">The instant, in UTC.</param>
    /// <returns>The instant as ISO 8601, or null.</returns>
    public static string? Instant(DateTime? utc) => utc is { } value ? TimeClock.FormatUtc(value) : null;

    /// <summary>Reads the findings of a timesheet.</summary>
    /// <param name="sheet">The timesheet.</param>
    /// <returns>The findings.</returns>
    public static IReadOnlyList<AttAnomalyDto> Anomalies(AttTimesheet sheet)
    {
        ArgumentNullException.ThrowIfNull(sheet);
        return AttAnomalyJson.Read(sheet.ComplianceAnomalies);
    }
}
