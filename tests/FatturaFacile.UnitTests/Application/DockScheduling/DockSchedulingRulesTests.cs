// <copyright file="DockSchedulingRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DockScheduling;
using FatturaFacile.Domain.DockScheduling;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.UnitTests.Application.DockScheduling;

public sealed class DockSchedulingRulesTests
{
    /// <summary>A Monday, in winter: Zurich is one hour ahead of UTC.</summary>
    private static readonly DateOnly Monday = new(2026, 3, 2);

    [Fact]
    public void OpenWindows_FollowsTheDefaultHoursAndClosesOnSunday()
    {
        var unit = Unit(profile: null);

        var windows = DockSlotPlanner.OpenWindows(unit, Monday);
        var sunday = DockSlotPlanner.OpenWindows(unit, Monday.AddDays(-1));

        Assert.NotEmpty(windows);
        Assert.Empty(sunday);
        Assert.All(windows, w => Assert.True(w.End > w.Start));
    }

    [Fact]
    public void OpenWindows_CutsTheBreaks()
    {
        var profile = new DockSchedulingDock
        {
            OperatingHours = DockTime.Write(new DockOperatingHours(
                new Dictionary<string, DockDayHours?>(StringComparer.Ordinal) { ["1"] = new("08:00", "17:00", [new("12:00", "13:00")]) },
                0)),
        };

        var windows = DockSlotPlanner.OpenWindows(Unit(profile), Monday);

        Assert.Equal(2, windows.Count);
        Assert.Equal(new DateTime(2026, 3, 2, 7, 0, 0, DateTimeKind.Utc), windows[0].Start);
        Assert.Equal(new DateTime(2026, 3, 2, 11, 0, 0, DateTimeKind.Utc), windows[0].End);
        Assert.Equal(new DateTime(2026, 3, 2, 12, 0, 0, DateTimeKind.Utc), windows[1].Start);
    }

    [Fact]
    public void Dock_TakesOnlyTheCargoItCanHandle()
    {
        var cold = Unit(new DockSchedulingDock { DockType = DockStatuses.ColdStorage, RequiredEquipment = DockTime.Write(new[] { "forklift" }) });
        var ramp = Unit(profile: null);

        Assert.True(cold.Takes(coldChain: true, ["forklift"]));
        Assert.False(cold.Takes(coldChain: false, ["pallet_jack"]));
        Assert.False(ramp.Takes(coldChain: true, []));
        Assert.True(ramp.Takes(coldChain: false, []));
    }

    [Fact]
    public void Ledger_DetectsAChangedMilestone()
    {
        var first = new DockMilestone { BookingId = Guid.CreateVersion7(), Sequence = 1, Milestone = "ARRIVED_AT_GATE", Hash = "0" };

        Assert.True(DockLedger.Verify([]));
        Assert.False(DockLedger.Verify([first]));
    }

    [Theory]
    [InlineData("TI 12-345", "TI12345")]
    [InlineData("ti12345", "TI12345")]
    [InlineData(null, "")]
    public void Plates_AreComparedWithoutSeparators(string? plate, string expected) => Assert.Equal(expected, DockTokens.NormalizePlate(plate));

    [Theory]
    [InlineData("it-CH", "it")]
    [InlineData("pl", "pl")]
    [InlineData("es", "en")]
    [InlineData(null, "en")]
    public void DriverLanguage_DefaultsToEnglish(string? locale, string expected) => Assert.Equal(expected, DockDictionary.Language(locale));

    [Fact]
    public void Filters_RefuseReversedRangesAndUnknownValues()
    {
        var list = new ListDockBookingsQueryValidator();
        var dwell = new ListDwellRecordsQueryValidator();
        var availability = new GetDockAvailabilityQueryValidator();
        var estimate = new EstimateDockSlotQueryValidator();

        Assert.True(list.Validate(new ListDockBookingsQuery("2026-03-01", "2026-03-02", "confirmed", null, "x", 1, 25)).IsValid);
        Assert.False(list.Validate(new ListDockBookingsQuery("2026-03-02", "2026-03-01", null, null, null, null, null)).IsValid);
        Assert.False(list.Validate(new ListDockBookingsQuery(null, null, "gone", null, null, 0, 500)).IsValid);
        Assert.False(dwell.Validate(new ListDwellRecordsQuery("yesterday", null, null, "nobody", null, null)).IsValid);
        Assert.False(new GetDwellKpisQueryValidator().Validate(new GetDwellKpisQuery(null, null, new string('a', 161), null)).IsValid);
        Assert.False(availability.Validate(new GetDockAvailabilityQuery(null, null, null, null, null, false, ["crane"], null)).IsValid);
        Assert.False(estimate.Validate(new EstimateDockSlotQuery(null, -1, null)).IsValid);
        Assert.True(estimate.Validate(new EstimateDockSlotQuery(null, null, null)).IsValid);
    }

    [Fact]
    public void Kiosk_RefusesOverlongCodesAndTooManyChannels()
    {
        var lookup = new LookupKioskBookingQueryValidator().Validate(new LookupKioskBookingQuery(new string('A', 81), null, null));
        var call = new CallTruckToDockCommandValidator().Validate(new CallTruckToDockCommand(Guid.CreateVersion7(), null, ["sms", "sms", "sms", "sms"]));

        Assert.False(lookup.IsValid);
        Assert.False(call.IsValid);
    }

    private static DockUnit Unit(DockSchedulingDock? profile)
    {
        var door = new DockDoor(Guid.CreateVersion7(), "D1", "Ramp", WmsDockDirections.Both, isActive: true, notes: null);
        return new DockUnit(door, profile);
    }
}
