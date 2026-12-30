// <copyright file="WorkflowBusinessTimeTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Workflows.Remote;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.UnitTests.Workflows;

/// <summary>Working hours, public holidays and approval secrets.</summary>
public sealed class WorkflowBusinessTimeTests
{
    private static readonly HashSet<DateOnly> NoHolidays = [];

    [Fact]
    public void Add_SkipsNightsWeekendsAndHolidays()
    {
        // Friday 4 December 2026, 16:00: one hour today, one on the next working day.
        Assert.Equal(Utc(12, 7, 10), WorkflowBusinessHours.Add(Utc(12, 4, 16), 2, Office(), NoHolidays));
        Assert.Equal(Utc(12, 8, 10), WorkflowBusinessHours.Add(Utc(12, 4, 16), 2, Office(), new HashSet<DateOnly> { new(2026, 12, 7) }));
        Assert.Equal(Utc(12, 4, 17), WorkflowBusinessHours.Add(Utc(12, 4, 3), 8, Office(), NoHolidays));
    }

    [Fact]
    public void Add_FallsBackToCalendarHours()
    {
        var closed = Office();
        closed.WorkHoursEnd = closed.WorkHoursStart;
        Assert.Equal(Utc(12, 5, 18), WorkflowBusinessHours.Add(Utc(12, 4, 16), 26, calendar: null, NoHolidays));
        Assert.Equal(Utc(12, 5, 18), WorkflowBusinessHours.Add(Utc(12, 4, 16), 26, closed, NoHolidays));
        Assert.Equal(Utc(12, 5, 18), WorkflowBusinessHours.Add(Utc(12, 4, 16), 26, new WorkflowBusinessCalendar { Timezone = "UTC", WorkMonday = false, WorkTuesday = false, WorkWednesday = false, WorkThursday = false, WorkFriday = false }, NoHolidays));
    }

    [Fact]
    public void Add_CountsInTheTimeZoneOfTheCalendar()
    {
        var rome = Office();
        rome.Timezone = "Europe/Rome";

        // 09:00 in Rome is 08:00 UTC in winter.
        Assert.Equal(Utc(12, 4, 9), WorkflowBusinessHours.Add(Utc(12, 4, 6), 1, rome, NoHolidays));
    }

    [Fact]
    public void Holidays_CoverSwissCantonsAndItalianPatronSaints()
    {
        var ticino = WorkflowHolidayCalendar.For("ch", 2026, "ti");
        Assert.Contains(ticino, h => h.Date == new DateOnly(2026, 3, 19) && string.Equals(h.Type, WorkflowHolidayTypes.Cantonal, StringComparison.Ordinal));
        Assert.Equal(ticino.Count, ticino.Select(h => h.Date).Distinct().Count());
        foreach (var canton in new[] { "ZH", "BE", "AG", "BS", "LU", "GE", "VD", "XX" })
        {
            Assert.True(WorkflowHolidayCalendar.For("CH", 2026, canton).Count >= 8);
        }

        var italy = WorkflowHolidayCalendar.For("IT", 2026, patronSaint: "06-24");
        Assert.Contains(italy, h => h.Date == new DateOnly(2026, 6, 24) && string.Equals(h.Type, WorkflowHolidayTypes.PatronSaint, StringComparison.Ordinal));
        Assert.Throws<ArgumentOutOfRangeException>(() => WorkflowHolidayCalendar.For("FR", 2026));
    }

    [Fact]
    public void Secrets_AreLongRandomAndStoredAsHashes()
    {
        var secret = WorkflowApprovalSecrets.Generate();
        Assert.Equal(64, secret.Length);
        Assert.NotEqual(secret, WorkflowApprovalSecrets.Generate());
        Assert.Equal(64, WorkflowApprovalSecrets.Hash(secret).Length);
        Assert.DoesNotContain(secret, WorkflowApprovalSecrets.Hash(secret), StringComparison.Ordinal);
    }

    private static WorkflowBusinessCalendar Office() => new()
    {
        Timezone = "UTC",
        WorkMonday = true,
        WorkTuesday = true,
        WorkWednesday = true,
        WorkThursday = true,
        WorkFriday = true,
        WorkHoursStart = new TimeOnly(9, 0),
        WorkHoursEnd = new TimeOnly(17, 0),
    };

    private static DateTime Utc(int month, int day, int hour) => new(2026, month, day, hour, 0, 0, DateTimeKind.Utc);
}
