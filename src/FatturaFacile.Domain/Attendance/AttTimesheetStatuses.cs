// <copyright file="AttTimesheetStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Attendance;

/// <summary>The states of a daily timesheet.</summary>
public static class AttTimesheetStatuses
{
    /// <summary>The day was computed and needs no decision.</summary>
    public const string Open = "open";

    /// <summary>The day has a finding the personnel office must acknowledge before the month can be closed.</summary>
    public const string AnomalyPending = "anomaly_pending";

    /// <summary>The personnel office acknowledged the day.</summary>
    public const string Validated = "validated";

    /// <summary>The month was closed and the day is locked.</summary>
    public const string ClosedForPayroll = "closed_for_payroll";

    /// <summary>Gets the states.</summary>
    public static IReadOnlyList<string> All { get; } = [Open, AnomalyPending, Validated, ClosedForPayroll];
}
