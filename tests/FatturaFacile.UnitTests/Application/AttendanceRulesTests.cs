// <copyright file="AttendanceRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Application.Attendance;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Attendance;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The geofence check, the day walk, the vocabularies, the validators and the hours source of the attendance module.</summary>
public sealed class AttendanceRulesTests
{
    private static readonly Guid UserId = Guid.NewGuid();
    private static readonly Guid SiteA = Guid.NewGuid();
    private static readonly Guid SiteB = Guid.NewGuid();

    /// <summary>The haversine distance between two cities is right to the kilometre.</summary>
    [Fact]
    public void Distance_IsTheGreatCircle()
    {
        var distance = GeofenceVerifier.DistanceMeters(47.3779, 8.5403, 46.9490, 7.4391);

        Assert.InRange(distance, 93_000, 96_000);
        Assert.Equal(0d, GeofenceVerifier.DistanceMeters(46, 9, 46, 9), 3);
    }

    /// <summary>The closest site that holds the position wins, and its Wi-Fi flag is reported.</summary>
    [Fact]
    public void Verify_PicksTheClosestSiteInside()
    {
        var sites = new[]
        {
            new GeofenceSiteSnapshot(SiteA, 46.0, 9.0, 200, ["Office"]),
            new GeofenceSiteSnapshot(SiteB, 46.0005, 9.0, 500, []),
        };

        var match = GeofenceVerifier.Verify(sites, 46.0001, 9.0, " office ", preferredSiteId: null);

        Assert.Equal(SiteA, match.SiteId);
        Assert.True(match.WithinGeofence);
        Assert.True(match.WifiMatched);
        Assert.InRange(match.DistanceMeters!.Value, 10, 12);
    }

    /// <summary>A known Wi-Fi network counts as presence outside the radius, and the closest site is reported otherwise.</summary>
    [Fact]
    public void Verify_FallsBackToWifi_ThenToTheClosestSite()
    {
        var sites = new[]
        {
            new GeofenceSiteSnapshot(SiteA, 46.0, 9.0, 100, ["Guest"]),
            new GeofenceSiteSnapshot(SiteB, 47.0, 9.0, 100, []),
        };

        var wifi = GeofenceVerifier.Verify(sites, 46.5, 9.0, "GUEST", preferredSiteId: null);
        var wifiOnly = GeofenceVerifier.Verify(sites, latitude: null, longitude: null, "guest", preferredSiteId: null);
        var outside = GeofenceVerifier.Verify(sites, 46.6, 9.0, "other", preferredSiteId: null);
        var none = GeofenceVerifier.Verify(sites, latitude: null, longitude: null, wifiSsid: null, preferredSiteId: null);
        var preferred = GeofenceVerifier.Verify(sites, 46.0, 9.0, wifiSsid: null, SiteB);
        var empty = GeofenceVerifier.Verify([], 46.0, 9.0, wifiSsid: null, preferredSiteId: null);

        Assert.Equal(SiteA, wifi.SiteId);
        Assert.InRange(wifi.DistanceMeters!.Value, 55_000, 56_000);
        Assert.True(wifi.WifiMatched);
        Assert.False(wifi.WithinGeofence);
        Assert.Equal(SiteA, wifiOnly.SiteId);
        Assert.Null(wifiOnly.DistanceMeters);
        Assert.Equal(SiteB, outside.SiteId);
        Assert.False(outside.WithinGeofence);
        Assert.False(outside.WifiMatched);
        Assert.Null(none.SiteId);
        Assert.Null(none.DistanceMeters);
        Assert.Equal(SiteB, preferred.SiteId);
        Assert.False(preferred.WithinGeofence);
        Assert.Null(empty.SiteId);
        Assert.Throws<ArgumentNullException>(() => GeofenceVerifier.Verify(null!, 1, 1, null, null));
    }

    /// <summary>A shift adds up its worked and break minutes, and an open shift reports its interval.</summary>
    [Fact]
    public void Walk_AddsUpShifts()
    {
        var events = new[]
        {
            Event(ClockEventTypes.In, 8, 0),
            Event(ClockEventTypes.BreakStart, 12, 0),
            Event(ClockEventTypes.BreakEnd, 12, 30),
            Event(ClockEventTypes.Out, 17, 0),
            Event(ClockEventTypes.In, 18, 0),
        };

        var days = AttendanceDays.Walk(events);

        var day = Assert.Single(days);
        Assert.Equal(new DateOnly(2027, 3, 10), day.Day);
        Assert.Equal(540 - 30, day.WorkedMinutes);
        Assert.Equal(30, day.BreakMinutes);
        Assert.True(day.IsOpen);
        Assert.True(day.IsWorking);
        Assert.Equal(AttendanceDays.Working, day.State);
        Assert.Equal(Utc(18, 0), day.IntervalStartedAt);
        Assert.Equal(Utc(8, 0), day.FirstInAt);
        Assert.Equal(Utc(17, 0), day.LastOutAt);
        Assert.Equal(5, day.EventIds.Count);
    }

    /// <summary>A shift on a break is open but not working, and a clock out ends a break.</summary>
    [Fact]
    public void Walk_HandlesBreaksAndClosedShifts()
    {
        var onBreak = AttendanceDays.Walk([Event(ClockEventTypes.In, 8, 0), Event(ClockEventTypes.BreakStart, 10, 0)]);
        var closedInBreak = AttendanceDays.Walk([Event(ClockEventTypes.In, 8, 0), Event(ClockEventTypes.BreakStart, 10, 0), Event(ClockEventTypes.Out, 10, 20)]);

        Assert.True(onBreak[0].IsOpen);
        Assert.False(onBreak[0].IsWorking);
        Assert.Equal(AttendanceDays.OnBreak, onBreak[0].State);
        Assert.Equal(120, onBreak[0].WorkedMinutes);
        Assert.False(closedInBreak[0].IsOpen);
        Assert.Equal(AttendanceDays.ClockedOut, closedInBreak[0].State);
        Assert.Null(closedInBreak[0].IntervalStartedAt);
        Assert.Equal(20, closedInBreak[0].BreakMinutes);
    }

    /// <summary>Events that do not fit the state are ignored, and a shift across midnight belongs to the day of its clock in.</summary>
    [Fact]
    public void Walk_IgnoresMisfits_AndKeepsTheStartDay()
    {
        var events = new[]
        {
            Event(ClockEventTypes.Out, 7, 0),
            Event(ClockEventTypes.BreakEnd, 7, 30),
            Event(ClockEventTypes.BreakStart, 7, 45),
            Event(ClockEventTypes.In, 22, 0),
            Event(ClockEventTypes.In, 22, 5),
            Event(ClockEventTypes.BreakEnd, 22, 10),
            Event(ClockEventTypes.Out, 23, 59),
            Event(ClockEventTypes.In, 22, 0, dayOffset: 1),
            Event(ClockEventTypes.Out, 6, 0, dayOffset: 2),
        };

        var days = AttendanceDays.Walk(events);

        Assert.Equal(2, days.Count);
        Assert.Equal(119, days[0].WorkedMinutes + days[0].BreakMinutes);
        Assert.Equal(new DateOnly(2027, 3, 11), days[1].Day);
        Assert.Equal(480, days[1].WorkedMinutes);
        Assert.Empty(AttendanceDays.Walk([]));
        Assert.Throws<ArgumentNullException>(() => AttendanceDays.Walk(null!));
        Assert.Equal(0, AttendanceDays.Minutes(Utc(10, 0), Utc(9, 0)));
    }

    /// <summary>The break the labour law requires grows with the worked minutes, in both regimes.</summary>
    /// <param name="jurisdiction">The labour regime.</param>
    /// <param name="worked">The worked minutes.</param>
    /// <param name="expected">The required break minutes.</param>
    [Theory]
    [InlineData("CH", 330, 0)]
    [InlineData("CH", 331, 15)]
    [InlineData("CH", 421, 30)]
    [InlineData("CH", 541, 60)]
    [InlineData("IT", 360, 0)]
    [InlineData("IT", 361, 10)]
    public void RequiredBreak_FollowsTheRegime(string jurisdiction, int worked, int expected) =>
        Assert.Equal(expected, AttendanceDays.RequiredBreakMinutes(jurisdiction, worked));

    /// <summary>The vocabularies map punches, channels and work modes.</summary>
    [Fact]
    public void Vocabularies_MapBothWays()
    {
        foreach (var kind in AttPunchKinds.All)
        {
            Assert.Equal(kind, AttPunchKinds.FromEventType(AttPunchKinds.ToEventType(kind)));
        }

        Assert.Equal("mobile", AttChannels.ToSource(AttChannels.MobileApp));
        Assert.Equal("badge", AttChannels.ToSource(AttChannels.Kiosk));
        Assert.Equal("terminal", AttChannels.ToSource(AttChannels.Terminal));
        Assert.Equal("manual", AttChannels.ToSource(AttChannels.Correction));
        Assert.Equal("web", AttChannels.ToSource(AttChannels.Web));
        Assert.False(AttWorkModes.CapturesPosition(AttWorkModes.RemoteSmartWorking));
        Assert.True(AttWorkModes.CapturesPosition(AttWorkModes.BusinessTrip));
        Assert.Equal("smart_working", AttWorkModes.ToLocation(AttWorkModes.RemoteSmartWorking));
        Assert.Equal("client_site", AttWorkModes.ToLocation(AttWorkModes.FieldClientSite));
        Assert.Equal("field", AttWorkModes.ToLocation(AttWorkModes.BusinessTrip));
        Assert.Equal("office", AttWorkModes.ToLocation(AttWorkModes.OnSiteOffice));
        Assert.Equal("CH", AttJurisdictions.FromCountry("ch"));
        Assert.Equal("IT", AttJurisdictions.FromCountry("DE"));
        Assert.Equal("IT", AttJurisdictions.FromCountry(null));
        Assert.Equal(3, AttEnforcementModes.All.Count);
        Assert.Equal(2, AttChannels.Employee.Count);
        Assert.Equal(5, AttChannels.All.Count);
        Assert.Equal(["a", "b"], AttendancePunches.SplitSsids("a\n b \n\n"));
        Assert.Empty(AttendancePunches.SplitSsids(null));
    }

    /// <summary>The punch validator knows the kinds, the pair of coordinates, the accuracy and the optional work mode.</summary>
    [Fact]
    public void PunchValidator_ChecksTheFields()
    {
        var validator = new RecordPunchCommandValidator();
        var valid = new RecordPunchCommand { Kind = new("clock_in"), WorkMode = new("on_site_office"), Latitude = new(46m), Longitude = new(9m), AccuracyMeters = new(20), Channel = new("web") };

        Assert.True(validator.Validate(valid).IsValid);
        Assert.True(validator.Validate(new RecordPunchCommand { Kind = new("break_end") }).IsValid);
        Assert.Contains("event_type", Fields(validator, new RecordPunchCommand { Kind = new("lunch"), RequireWorkMode = true }));
        Assert.Contains("work_mode", Fields(validator, new RecordPunchCommand { Kind = new("lunch"), RequireWorkMode = true }));
        Assert.Contains("longitude", Fields(validator, valid with { Longitude = default }));
        Assert.Contains("latitude", Fields(validator, valid with { Latitude = default }));
        Assert.Contains("latitude", Fields(validator, valid with { Latitude = new(91m) }));
        Assert.Contains("accuracy_meters", Fields(validator, valid with { AccuracyMeters = new(100_001) }));
        Assert.Contains("accuracy_meters", Fields(validator, valid with { AccuracyMeters = new(-1) }));
        Assert.Contains("channel", Fields(validator, valid with { Channel = new("kiosk_badge_nfc_qr") }));
        Assert.Contains("notes", Fields(validator, valid with { Notes = new(new string('x', 1001)) }));
        Assert.Contains("wifi_ssid", Fields(validator, valid with { WifiSsid = new(new string('x', 65)) }));
    }

    /// <summary>The consent must be sent and accepted.</summary>
    [Fact]
    public void ConsentValidator_RequiresAcceptance()
    {
        var validator = new AcceptGpsConsentCommandValidator();

        Assert.True(validator.Validate(new AcceptGpsConsentCommand { Accepted = new(true) }).IsValid);
        Assert.Contains("accepted", Fields(validator, new AcceptGpsConsentCommand { Accepted = new(false) }));
        Assert.Contains("accepted", Fields(validator, new AcceptGpsConsentCommand()));
    }

    /// <summary>The daily entry needs a day, a duration of at most a day and a work mode.</summary>
    [Fact]
    public void DayValidator_ChecksTheEntry()
    {
        var validator = new RecordSimplifiedDayCommandValidator();
        var valid = new RecordSimplifiedDayCommand { WorkDate = new(new DateOnly(2027, 3, 10)), DurationMinutes = new(480), WorkMode = new("remote_smart_working") };

        Assert.True(validator.Validate(valid).IsValid);
        Assert.Contains("work_date", Fields(validator, new RecordSimplifiedDayCommand()));
        Assert.Contains("duration_minutes", Fields(validator, new RecordSimplifiedDayCommand()));
        Assert.Contains("work_mode", Fields(validator, new RecordSimplifiedDayCommand()));
        Assert.Contains("duration_minutes", Fields(validator, valid with { DurationMinutes = new(1441) }));
        Assert.Contains("channel", Fields(validator, valid with { Channel = new("terminal") }));
    }

    /// <summary>The settings validator keeps the ranges and the minimum retention.</summary>
    [Fact]
    public void SettingsValidator_ChecksTheRanges()
    {
        var validator = new SaveAttendanceSettingsCommandValidator();

        Assert.True(validator.Validate(new SaveAttendanceSettingsCommand()).IsValid);
        Assert.True(validator.Validate(new SaveAttendanceSettingsCommand { RetentionLockYears = new(5), StandardDailyMinutes = new(480), GeofenceEnforcementMode = new("strict_block") }).IsValid);
        var fields = Fields(
            validator,
            new SaveAttendanceSettingsCommand
            {
                DefaultCountryRegime = new("DE"),
                StandardDailyMinutes = new(59),
                StandardWeeklyMinutes = new(3601),
                AnnualOvertimeCapMinutes = new(-1),
                GeofenceEnforcementMode = new("maybe"),
                GpsPrivacyDisclosureKey = new(new string('k', 121)),
                RetentionLockYears = new(4),
            });
        foreach (var key in new[] { "default_country_regime", "standard_daily_minutes", "standard_weekly_minutes", "annual_overtime_cap_minutes", "geofence_enforcement_mode", "gps_privacy_disclosure_key", "retention_lock_years" })
        {
            Assert.Contains(key, fields);
        }
    }

    /// <summary>A site needs a name, a code, a country and a position when created, and is checked only when sent on update.</summary>
    [Fact]
    public void SiteValidators_ChecksTheFields()
    {
        var create = new CreateGeofenceSiteCommandValidator();
        var update = new UpdateGeofenceSiteCommandValidator();
        var valid = new GeofenceSiteFields { Name = new("Zurich"), Code = new("ZRH-1"), CountryCode = new("CH"), Latitude = new(47.37m), Longitude = new(8.54m), RadiusMeters = new(150), AllowedWifiSsids = new(["Office"]) };

        Assert.True(create.Validate(new CreateGeofenceSiteCommand { Fields = valid }).IsValid);
        Assert.True(update.Validate(new UpdateGeofenceSiteCommand { Fields = new() }).IsValid);
        var missing = Fields(create, new CreateGeofenceSiteCommand());
        foreach (var key in new[] { "name", "code", "country_code", "latitude", "longitude" })
        {
            Assert.Contains(key, missing);
        }

        var bad = Fields(
            update,
            new UpdateGeofenceSiteCommand
            {
                Fields = valid with
                {
                    Code = new("bad code!"),
                    CountryCode = new("FR"),
                    RadiusMeters = new(9),
                    AllowedWifiSsids = new([.. Enumerable.Repeat(new string('w', 65), 21)]),
                },
            });
        foreach (var key in new[] { "code", "country_code", "radius_meters", "allowed_wifi_ssids" })
        {
            Assert.Contains(key, bad);
        }

        Assert.Throws<ArgumentNullException>(() => GeofenceSiteRules.Check([], null!, Presence.Optional));
    }

    /// <summary>The fields that were sent fill a site, a Wi-Fi list is trimmed and unique, and an empty list clears it.</summary>
    [Fact]
    public void Fill_CopiesOnlyWhatWasSent()
    {
        var site = new AttGeofenceSite { Name = "Old", Code = "OLD", Address = "Street", RadiusMeters = 150 };

        GeofenceSiteBook.Fill(site, new GeofenceSiteFields { Name = new("New"), AllowedWifiSsids = new([" a ", "a", "b", " "]), IsActive = new(false), RadiusMeters = new(300), Address = new(null) });

        Assert.Equal("New", site.Name);
        Assert.Equal("OLD", site.Code);
        Assert.Null(site.Address);
        Assert.Equal(300, site.RadiusMeters);
        Assert.False(site.IsActive);
        Assert.Equal("a\nb", site.AllowedWifiSsids);
        GeofenceSiteBook.Fill(site, new GeofenceSiteFields { AllowedWifiSsids = new([]) });
        Assert.Null(site.AllowedWifiSsids);
        GeofenceSiteBook.Fill(site, new GeofenceSiteFields { AllowedWifiSsids = new(null), CountryCode = new("IT"), Latitude = new(1m), Longitude = new(2m) });
        Assert.Equal("IT", site.CountryCode);
        Assert.Equal(2m, site.Longitude);
        Assert.Throws<ArgumentNullException>(() => GeofenceSiteBook.Fill(null!, new GeofenceSiteFields()));
        Assert.Throws<ArgumentNullException>(() => GeofenceSiteBook.Fill(site, null!));
    }

    /// <summary>The clocked hours add the punches and the daily durations of the days without punches.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task HoursSource_AddsPunchesAndDailyDurations()
    {
        var events = new Mock<IRepository<ClockEvent>>();
        var days = new Mock<IRepository<DailyTimeRecord>>();
        _ = events.Setup(r => r.ListAsync(It.IsAny<Expression<Func<ClockEvent, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([Event(ClockEventTypes.In, 8, 0), Event(ClockEventTypes.Out, 16, 30), Event(ClockEventTypes.In, 8, 0, dayOffset: -3), Event(ClockEventTypes.Out, 9, 0, dayOffset: -3)]);
        _ = days.Setup(r => r.ListAsync(It.IsAny<Expression<Func<DailyTimeRecord, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(
            [
                new DailyTimeRecord { UserId = UserId, WorkDate = new DateOnly(2027, 3, 10), WorkedMinutes = 999 },
                new DailyTimeRecord { UserId = UserId, WorkDate = new DateOnly(2027, 3, 9), WorkedMinutes = 450 },
                new DailyTimeRecord { UserId = UserId, WorkDate = new DateOnly(2027, 3, 8), WorkedMinutes = 0 },
            ]);
        var source = new AttendanceClockHoursSource(events.Object, days.Object);

        var hours = await source.ClockedHoursAsync(UserId, new DateOnly(2027, 3, 8), new DateOnly(2027, 3, 11), CancellationToken.None);

        Assert.Equal(8.5m, hours[new DateOnly(2027, 3, 10)]);
        Assert.Equal(7.5m, hours[new DateOnly(2027, 3, 9)]);
        Assert.Equal(2, hours.Count);
        Assert.False(hours.ContainsKey(new DateOnly(2027, 3, 8)));
    }

    private static HashSet<string> Fields<T>(FluentValidation.IValidator<T> validator, T command) =>
        [.. validator.Validate(command).Errors.Select(e => e.PropertyName)];

    private static DateTime Utc(int hour, int minute, int dayOffset = 0) => new DateTime(2027, 3, 10, 0, 0, 0, DateTimeKind.Utc).AddDays(dayOffset).AddHours(hour).AddMinutes(minute);

    private static ClockEvent Event(string type, int hour, int minute, int dayOffset = 0) =>
        new() { UserId = UserId, EventType = type, OccurredAt = Utc(hour, minute, dayOffset) };
}
