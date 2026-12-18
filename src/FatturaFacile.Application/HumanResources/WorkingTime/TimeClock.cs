// <copyright file="TimeClock.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.HumanResources.WorkingTime;

/// <summary>
/// The time rules of the working time records: instants are stored in UTC and evaluated in Europe/Zurich (art. 46 LL,
/// art. 73 OLL 1), the zone every record of the module is reasoned in.
/// </summary>
public static class TimeClock
{
    /// <summary>The identifier of the time zone of the records.</summary>
    public const string ZoneId = "Europe/Zurich";

    private const string IsoFormat = "yyyy-MM-dd'T'HH:mm:sszzz";

    private const string UtcFormat = "yyyy-MM-dd'T'HH:mm:ss'Z'";

    private static readonly TimeZoneInfo Zone = TimeZoneInfo.FindSystemTimeZoneById(ZoneId);

    /// <summary>Reads a UTC instant from the database, whatever kind it carries.</summary>
    /// <param name="value">The stored value.</param>
    /// <returns>The same instant, marked as UTC.</returns>
    public static DateTime AsUtc(DateTime value) => DateTime.SpecifyKind(value, DateTimeKind.Utc);

    /// <summary>Converts an instant to the local time of the records.</summary>
    /// <param name="utc">The instant in UTC.</param>
    /// <returns>The instant with its local offset.</returns>
    public static DateTimeOffset ToLocal(DateTime utc) => TimeZoneInfo.ConvertTime(new DateTimeOffset(AsUtc(utc)), Zone);

    /// <summary>Writes an instant as ISO 8601 in the local time of the records.</summary>
    /// <param name="utc">The instant in UTC.</param>
    /// <returns>The text ("2026-12-18T10:30:00+01:00").</returns>
    public static string Format(DateTime utc) => ToLocal(utc).ToString(IsoFormat, CultureInfo.InvariantCulture);

    /// <summary>Writes an instant as ISO 8601 in UTC.</summary>
    /// <param name="utc">The instant in UTC.</param>
    /// <returns>The text ("2026-12-18T09:30:00Z").</returns>
    public static string FormatUtc(DateTime utc) => AsUtc(utc).ToString(UtcFormat, CultureInfo.InvariantCulture);

    /// <summary>Gets the local day of an instant.</summary>
    /// <param name="utc">The instant in UTC.</param>
    /// <returns>The local day.</returns>
    public static DateOnly LocalDay(DateTime utc) => DateOnly.FromDateTime(ToLocal(utc).DateTime);

    /// <summary>Gets the instant a local day starts.</summary>
    /// <param name="day">The local day.</param>
    /// <returns>The instant in UTC.</returns>
    public static DateTime StartOfDayUtc(DateOnly day) => ToUtc(day.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified));

    /// <summary>Cuts an instant to the whole minute.</summary>
    /// <param name="value">The instant.</param>
    /// <returns>The instant without seconds.</returns>
    public static DateTime StartOfMinute(DateTime value) => new(value.Ticks - (value.Ticks % TimeSpan.TicksPerMinute), value.Kind);

    /// <summary>Cuts an instant to the whole second.</summary>
    /// <param name="value">The instant.</param>
    /// <returns>The instant without fractions of a second.</returns>
    public static DateTime StartOfSecond(DateTime value) => new(value.Ticks - (value.Ticks % TimeSpan.TicksPerSecond), value.Kind);

    /// <summary>Reads an instant written by a client: with an offset it is taken as sent, without one it is local time.</summary>
    /// <param name="text">The text.</param>
    /// <param name="utc">The instant in UTC.</param>
    /// <returns>Whether the text is a date or a date and time.</returns>
    public static bool TryParse(string? text, out DateTime utc)
    {
        utc = default;
        if (string.IsNullOrWhiteSpace(text)
            || !DateTime.TryParse(text.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var parsed))
        {
            return false;
        }

        utc = parsed.Kind == DateTimeKind.Unspecified ? ToUtc(parsed) : parsed.ToUniversalTime();

        return true;
    }

    /// <summary>Converts a local wall time of the records to UTC; a time inside the spring gap moves to the first instant after it.</summary>
    /// <param name="local">The local wall time.</param>
    /// <returns>The instant in UTC.</returns>
    public static DateTime ToUtc(DateTime local)
    {
        var unspecified = DateTime.SpecifyKind(local, DateTimeKind.Unspecified);

        // A wall time inside the spring gap does not exist: it moves to the first instant after the gap.
        return Zone.IsInvalidTime(unspecified)
            ? TimeZoneInfo.ConvertTimeToUtc(unspecified.AddHours(1), Zone)
            : TimeZoneInfo.ConvertTimeToUtc(unspecified, Zone);
    }
}
