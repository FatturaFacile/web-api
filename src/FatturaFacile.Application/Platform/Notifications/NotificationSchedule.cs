// <copyright file="NotificationSchedule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>When a held message may leave: snooze, quiet hours and digests, in the time zone of the user.</summary>
public static class NotificationSchedule
{
    private const int DigestHour = 8;

    /// <summary>Gets until when the user must not be disturbed.</summary>
    /// <param name="setting">The settings.</param>
    /// <param name="now">The current UTC time.</param>
    /// <returns>The end in UTC, or <see langword="null"/> when the user can be reached now.</returns>
    public static DateTime? SilencedUntil(UserNotificationSetting setting, DateTime now)
    {
        ArgumentNullException.ThrowIfNull(setting);
        DateTime? until = setting.MutedUntil is { } muted && muted > now ? muted : null;
        if (!setting.QuietHoursEnabled
            || !TimeOnly.TryParseExact(setting.QuietStart, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var start)
            || !TimeOnly.TryParseExact(setting.QuietEnd, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var end))
        {
            return until;
        }

        var zone = Zone(setting.Timezone);
        var local = TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(until ?? now, DateTimeKind.Utc), zone);
        var time = TimeOnly.FromDateTime(local);
        if (!time.IsBetween(start, end))
        {
            return until;
        }

        var day = DateOnly.FromDateTime(local);
        return ToUtc(time < end ? day.ToDateTime(end) : day.AddDays(1).ToDateTime(end), zone);
    }

    /// <summary>Gets the next digest time: 08:00 every day, or on Monday.</summary>
    /// <param name="frequency">The frequency.</param>
    /// <param name="timezone">The IANA time zone.</param>
    /// <param name="now">The current UTC time.</param>
    /// <returns>The time in UTC.</returns>
    public static DateTime NextDigest(string frequency, string timezone, DateTime now)
    {
        var zone = Zone(timezone);
        var local = TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(now, DateTimeKind.Utc), zone);
        var day = DateOnly.FromDateTime(local);
        if (local.Hour >= DigestHour)
        {
            day = day.AddDays(1);
        }

        if (string.Equals(frequency, "weekly_digest", StringComparison.Ordinal))
        {
            day = day.AddDays(((int)DayOfWeek.Monday - (int)day.DayOfWeek + 7) % 7);
        }

        return ToUtc(day.ToDateTime(new TimeOnly(DigestHour, 0)), zone);
    }

    private static TimeZoneInfo Zone(string id) => TimeZoneInfo.TryFindSystemTimeZoneById(id, out var zone) ? zone : TimeZoneInfo.Utc;

    private static DateTime ToUtc(DateTime local, TimeZoneInfo zone) =>
        TimeZoneInfo.ConvertTimeToUtc(zone.IsInvalidTime(local) ? local.AddHours(1) : local, zone);
}
