// <copyright file="RosterZones.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ShiftPlanning;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>The time zones of the jurisdictions of the roster: Europe/Zurich for Switzerland, Europe/Rome for Italy.</summary>
public static class RosterZones
{
    private static readonly TimeZoneInfo Zurich = TimeZoneInfo.FindSystemTimeZoneById("Europe/Zurich");

    private static readonly TimeZoneInfo Rome = TimeZoneInfo.FindSystemTimeZoneById("Europe/Rome");

    /// <summary>Gets the time zone of a jurisdiction.</summary>
    /// <param name="jurisdiction">The jurisdiction.</param>
    /// <returns>The time zone.</returns>
    public static TimeZoneInfo For(string jurisdiction) =>
        string.Equals(jurisdiction, RosterJurisdictions.Italy, StringComparison.Ordinal) ? Rome : Zurich;

    /// <summary>Converts a local day and time of a jurisdiction to UTC.</summary>
    /// <param name="jurisdiction">The jurisdiction.</param>
    /// <param name="day">The local day.</param>
    /// <param name="time">The local time.</param>
    /// <returns>The UTC instant; a time skipped by the change to summer time moves one hour on.</returns>
    public static DateTime ToUtc(string jurisdiction, DateOnly day, TimeOnly time)
    {
        var zone = For(jurisdiction);
        var local = DateTime.SpecifyKind(day.ToDateTime(time), DateTimeKind.Unspecified);
        if (zone.IsInvalidTime(local))
        {
            local = local.AddHours(1);
        }

        return TimeZoneInfo.ConvertTimeToUtc(local, zone);
    }

    /// <summary>Gets the start of a local day as a UTC instant.</summary>
    /// <param name="jurisdiction">The jurisdiction.</param>
    /// <param name="day">The local day.</param>
    /// <returns>The UTC instant.</returns>
    public static DateTime StartOfDayUtc(string jurisdiction, DateOnly day) => ToUtc(jurisdiction, day, TimeOnly.MinValue);

    /// <summary>Gets the local day of a UTC instant.</summary>
    /// <param name="jurisdiction">The jurisdiction.</param>
    /// <param name="utc">The UTC instant.</param>
    /// <returns>The local day.</returns>
    public static DateOnly LocalDay(string jurisdiction, DateTime utc) =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), For(jurisdiction)));

    /// <summary>Gets the Monday of the local week of a UTC instant.</summary>
    /// <param name="jurisdiction">The jurisdiction.</param>
    /// <param name="utc">The UTC instant.</param>
    /// <returns>The Monday.</returns>
    public static DateOnly WeekStart(string jurisdiction, DateTime utc)
    {
        var day = LocalDay(jurisdiction, utc);
        return day.AddDays(-(((int)day.DayOfWeek + 6) % 7));
    }

    /// <summary>Gets the Unix time in seconds of a UTC instant.</summary>
    /// <param name="utc">The UTC instant.</param>
    /// <returns>The seconds.</returns>
    public static long Seconds(DateTime utc) => new DateTimeOffset(DateTime.SpecifyKind(utc, DateTimeKind.Utc)).ToUnixTimeSeconds();
}
