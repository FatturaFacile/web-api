// <copyright file="AttAnomalyCodes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Attendance;

/// <summary>The stable codes of the findings of the labour law evaluation of a day; the client translates them.</summary>
public static class AttAnomalyCodes
{
    /// <summary>The break is shorter than art. 15 ArG requires.</summary>
    public const string ChArgArt15BreakShortfall = "CH_ARG_ART15_BREAK_SHORTFALL";

    /// <summary>The daily rest is under 11 hours (art. 15a ArG).</summary>
    public const string ChArgDailyRestUnder11h = "CH_ARG_DAILY_REST_UNDER_11H";

    /// <summary>The week is above the legal maximum (art. 9 ArG).</summary>
    public const string ChArgWeeklyMaxExceeded = "CH_ARG_WEEKLY_MAX_EXCEEDED";

    /// <summary>The break above six hours is missing (art. 8 D.Lgs. 66/2003).</summary>
    public const string ItDlgs66Break6hMissing = "IT_DLGS66_BREAK_6H_MISSING";

    /// <summary>The daily rest is under 11 hours (art. 7 D.Lgs. 66/2003).</summary>
    public const string ItDlgs66Rest11hViolation = "IT_DLGS66_REST_11H_VIOLATION";

    /// <summary>The average week of the reference period is above 48 hours (art. 4 D.Lgs. 66/2003).</summary>
    public const string ItDlgs66Weekly48hAvgExceeded = "IT_DLGS66_WEEKLY_48H_AVG_EXCEEDED";

    /// <summary>The annual overtime cap is exceeded (art. 5 D.Lgs. 66/2003).</summary>
    public const string ItDlgs66AnnualOvertimeCapExceeded = "IT_DLGS66_ANNUAL_OVERTIME_CAP_EXCEEDED";

    /// <summary>The weekly rest of 35 consecutive hours is missing (art. 9 D.Lgs. 66/2003).</summary>
    public const string ItDlgs66WeeklyRest35hViolation = "IT_DLGS66_WEEKLY_REST_35H_VIOLATION";

    /// <summary>The telework quota of the cross-border commuter is reached or exceeded.</summary>
    public const string FrontaliereTelework25PctThresholdWarning = "FRONTALIERE_TELEWORK_25PCT_THRESHOLD_WARNING";

    /// <summary>The shift has no clock out.</summary>
    public const string MissingClockOut = "MISSING_CLOCK_OUT";

    /// <summary>An on-site punch was outside every geofence.</summary>
    public const string OutsideGeofence = "OUTSIDE_GEOFENCE";

    /// <summary>Tells whether a finding needs a decision of the personnel office before the month can be closed.</summary>
    /// <param name="code">The code.</param>
    /// <returns>True for a forgotten clock out and a punch outside the geofence.</returns>
    public static bool NeedsReview(string code) =>
        string.Equals(code, MissingClockOut, StringComparison.Ordinal) || string.Equals(code, OutsideGeofence, StringComparison.Ordinal);
}
