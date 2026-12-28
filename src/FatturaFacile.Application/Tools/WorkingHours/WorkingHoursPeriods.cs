// <copyright file="WorkingHoursPeriods.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.WorkingHours;

/// <summary>The periods of a timesheet.</summary>
public static class WorkingHoursPeriods
{
    /// <summary>The week from Monday that holds the anchor day.</summary>
    public const string Week = "week";

    /// <summary>Two weeks from that Monday.</summary>
    public const string TwoWeeks = "two_weeks";

    /// <summary>The month of the anchor day.</summary>
    public const string Month = "month";
}
