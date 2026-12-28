// <copyright file="WorkingHoursStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.WorkingHours;

/// <summary>What the entry of a day says.</summary>
public static class WorkingHoursStatuses
{
    /// <summary>The day counts.</summary>
    public const string Ok = "ok";

    /// <summary>Nothing was entered.</summary>
    public const string Empty = "empty";

    /// <summary>Only the start or only the end was entered.</summary>
    public const string Incomplete = "incomplete";

    /// <summary>Start and end are equal: the day is not counted as 24 hours.</summary>
    public const string SameTime = "same_time";

    /// <summary>The break is longer than the shift.</summary>
    public const string PauseExceedsShift = "pause_exceeds_shift";
}
