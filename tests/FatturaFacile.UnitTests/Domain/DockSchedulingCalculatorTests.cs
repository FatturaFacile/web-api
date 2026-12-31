// <copyright file="DockSchedulingCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DockScheduling;

namespace FatturaFacile.UnitTests.Domain;

public sealed class DockSchedulingCalculatorTests
{
    private static readonly DateTime Start = new(2026, 3, 2, 8, 0, 0, DateTimeKind.Utc);

    [Theory]
    [InlineData(0, 0, null, 15)]
    [InlineData(10, 4, null, 45)]
    [InlineData(10, 0, 10, 60)]
    [InlineData(1000, 0, null, 240)]
    public void SlotDuration_IsClampedAndRoundedToTheGrid(int pallets, int parcels, int? capacity, int expected) =>
        Assert.Equal(expected, SlotDurationCalculator.Calculate(pallets, parcels, rules: null, capacity).DurationMinutes);

    [Theory]
    [InlineData(0, 60, false, "within_grace_period")]
    [InlineData(0, 200, false, "facility_delay_demurrage_risk")]
    [InlineData(30, 200, false, "carrier_late_arrival_excluded")]
    [InlineData(30, 200, true, "force_majeure")]
    public void Dwell_IsClassifiedByWhoIsLiable(int late, int stay, bool forceMajeure, string expected)
    {
        var arrival = Start.AddMinutes(late);
        var times = new DwellTimes(Start, arrival, arrival.AddMinutes(10), arrival.AddMinutes(20), arrival.AddMinutes(40), arrival.AddMinutes(stay));

        var metrics = DwellComplianceCalculator.Calculate(times, 90, 15, forceMajeure, arrival.AddDays(1));

        Assert.Equal(expected, metrics.LiabilityClassification);
        Assert.Equal(stay, metrics.TotalYardDwellMinutes);
        Assert.Equal(10, metrics.WaitingBeforeDockMinutes);
        Assert.Equal(20, metrics.ActiveOperationMinutes);
    }

    [Fact]
    public void Dwell_WithoutArrivalIsZero()
    {
        var metrics = DwellComplianceCalculator.Calculate(new DwellTimes(Start, null, null, null, null, null), 90, 15, forceMajeure: false, Start);

        Assert.Equal((0, "within_grace_period"), (metrics.TotalYardDwellMinutes, metrics.LiabilityClassification));
    }
}
