// <copyright file="NotificationScheduleTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Platform.Notifications;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.UnitTests.Application.Platform;

/// <summary>Quiet hours, snooze, digest times and e-mail rendering.</summary>
public sealed class NotificationScheduleTests
{
    /// <summary>A window over midnight holds the message until its end; outside it nothing is held.</summary>
    /// <param name="hour">The UTC hour.</param>
    /// <param name="endDay">The day of the expected release, zero for none.</param>
    [Theory]
    [InlineData(23, 11)]
    [InlineData(5, 10)]
    [InlineData(12, 0)]
    public void SilencedUntil_AppliesTheOvernightWindow(int hour, int endDay)
    {
        var setting = new UserNotificationSetting { QuietHoursEnabled = true, QuietStart = "20:00", QuietEnd = "08:00", Timezone = "UTC" };

        var until = NotificationSchedule.SilencedUntil(setting, new DateTime(2026, 3, 10, hour, 0, 0, DateTimeKind.Utc));

        Assert.Equal(endDay == 0 ? null : new DateTime(2026, 3, endDay, 8, 0, 0, DateTimeKind.Utc), until);
    }

    /// <summary>A snooze holds the message even without quiet hours.</summary>
    [Fact]
    public void SilencedUntil_HonoursTheSnooze()
    {
        var now = new DateTime(2026, 3, 10, 12, 0, 0, DateTimeKind.Utc);
        var setting = new UserNotificationSetting { MutedUntil = now.AddHours(2) };

        Assert.Equal(now.AddHours(2), NotificationSchedule.SilencedUntil(setting, now));
        Assert.Null(NotificationSchedule.SilencedUntil(setting, now.AddHours(3)));
    }

    /// <summary>Digests leave at 08:00, the weekly one on Monday.</summary>
    [Fact]
    public void NextDigest_IsTheNextMorningOrMonday()
    {
        var tuesday = new DateTime(2026, 3, 10, 9, 0, 0, DateTimeKind.Utc);

        Assert.Equal(new DateTime(2026, 3, 11, 8, 0, 0, DateTimeKind.Utc), NotificationSchedule.NextDigest("daily_digest", "UTC", tuesday));
        Assert.Equal(new DateTime(2026, 3, 16, 8, 0, 0, DateTimeKind.Utc), NotificationSchedule.NextDigest("weekly_digest", "UTC", tuesday));
    }

    /// <summary>Values are encoded in the HTML part only.</summary>
    [Fact]
    public void Render_EncodesValuesInHtml()
    {
        var template = new NotificationEmailTemplate { Subject = "{{ title }}", BodyHtml = "<p>{{ message }}</p>" };

        var mail = NotificationEmailRenderer.Render(template, branding: null, new Dictionary<string, string>(StringComparer.Ordinal) { ["title"] = "A & B", ["message"] = "<b>" });

        Assert.Equal("A & B", mail.Subject);
        Assert.Contains("&lt;b&gt;", mail.Html, StringComparison.Ordinal);
        Assert.Contains("<b>", mail.Text, StringComparison.Ordinal);
    }
}
