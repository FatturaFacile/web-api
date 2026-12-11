// <copyright file="InventoryPeriodRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Periods;

namespace FatturaFacile.UnitTests.Application.Inventory;

public sealed class InventoryPeriodRulesTests
{
    [Theory]
    [InlineData("2026-01", true)]
    [InlineData("2026-12", true)]
    [InlineData("2026-00", false)]
    [InlineData("2026-13", false)]
    [InlineData("26-11", false)]
    [InlineData("2026-1", false)]
    [InlineData("2026-11-01", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void IsValid_AcceptsOnlyAMonthWrittenYyyyMm(string? period, bool expected)
        => Assert.Equal(expected, InventoryPeriodRules.IsValid(period));

    [Theory]
    [InlineData("2026-02", "2026-02-01", "2026-02-28")]
    [InlineData("2028-02", "2028-02-01", "2028-02-29")]
    [InlineData("2026-12", "2026-12-01", "2026-12-31")]
    [InlineData("2026-04", "2026-04-01", "2026-04-30")]
    public void Bounds_GivesTheFirstAndTheLastDay(string period, string first, string last)
    {
        var (start, end) = InventoryPeriodRules.Bounds(period);

        Assert.Equal(DateOnly.Parse(first, System.Globalization.CultureInfo.InvariantCulture), start);
        Assert.Equal(DateOnly.Parse(last, System.Globalization.CultureInfo.InvariantCulture), end);
    }

    [Fact]
    public void Bounds_RefusesAMissingPeriod()
        => _ = Assert.Throws<ArgumentNullException>(() => InventoryPeriodRules.Bounds(null!));

    [Fact]
    public void Statuses_ListTheTwoClosingStatuses()
        => Assert.Equal(["closed", "reopened"], InventoryPeriodRules.Statuses);
}
