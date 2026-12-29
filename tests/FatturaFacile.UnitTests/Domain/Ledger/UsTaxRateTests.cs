// <copyright file="UsTaxRateTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class UsTaxRateTests
{
    private static readonly DateOnly Start = new(2026, 1, 1);

    [Fact]
    public void Constructor_KeepsTheFields()
    {
        var jurisdiction = Guid.NewGuid();

        var rate = new UsTaxRate(jurisdiction, 7.25m, Start, new DateOnly(2026, 12, 31), appliesToShipping: true);

        Assert.Equal((jurisdiction, 7.25m, Start, new DateOnly(2026, 12, 31), true), (rate.JurisdictionId, rate.RatePercent, rate.EffectiveFrom, rate.EffectiveTo, rate.AppliesToShipping));
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(25.01)]
    public void Constructor_RejectsARateOutOfRange(double value) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new UsTaxRate(Guid.NewGuid(), Math.Round((decimal)value, 8, MidpointRounding.ToEven), Start, null, appliesToShipping: false));

    [Fact]
    public void Constructor_AcceptsTheLimits()
    {
        var lowest = new UsTaxRate(Guid.NewGuid(), 0m, Start, Start, appliesToShipping: false);
        var highest = new UsTaxRate(Guid.NewGuid(), 25m, Start, null, appliesToShipping: false);

        Assert.Equal((0m, 25m), (lowest.RatePercent, highest.RatePercent));
    }

    [Fact]
    public void Constructor_RejectsAPeriodThatEndsBeforeItStarts() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new UsTaxRate(Guid.NewGuid(), 5m, Start, Start.AddDays(-1), appliesToShipping: false));

    [Fact]
    public void Revise_ReplacesTheFigures()
    {
        var rate = new UsTaxRate(Guid.NewGuid(), 5m, Start, null, appliesToShipping: false);

        rate.Revise(6m, Start.AddDays(1), null, appliesToShipping: true);

        Assert.Equal((6m, Start.AddDays(1), true), (rate.RatePercent, rate.EffectiveFrom, rate.AppliesToShipping));
    }

    [Fact]
    public void IsEffectiveOn_ChecksTheClosedPeriod()
    {
        var rate = new UsTaxRate(Guid.NewGuid(), 5m, Start, new DateOnly(2026, 1, 31), appliesToShipping: false);

        Assert.False(rate.IsEffectiveOn(Start.AddDays(-1)));
        Assert.True(rate.IsEffectiveOn(Start));
        Assert.True(rate.IsEffectiveOn(new DateOnly(2026, 1, 31)));
        Assert.False(rate.IsEffectiveOn(new DateOnly(2026, 2, 1)));
    }

    [Fact]
    public void IsEffectiveOn_AnOpenPeriodNeverEnds()
    {
        var rate = new UsTaxRate(Guid.NewGuid(), 5m, Start, null, appliesToShipping: false);

        Assert.True(rate.IsEffectiveOn(new DateOnly(2099, 1, 1)));
    }

    [Fact]
    public void AssignTenant_KeepsTheTenant()
    {
        var rate = new UsTaxRate(Guid.NewGuid(), 5m, Start, null, appliesToShipping: false);
        var tenant = Guid.NewGuid();

        rate.AssignTenant(tenant);

        Assert.Equal(tenant, rate.TenantId);
    }
}
