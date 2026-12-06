// <copyright file="SupplierPriceListTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Domain.Procurement;

public sealed class SupplierPriceListTests
{
    [Fact]
    public void New_NormalizesTheCurrencyAndRoundsToFourDecimals()
    {
        var catalog = Guid.NewGuid();

        var price = new SupplierPriceList(catalog, " chf ", 10.00005m, 1.23456m, TestDays.Of("2026-01-01"), null);

        Assert.Equal((catalog, "CHF", 10.0001m, 1.2346m), (price.SupplierCatalogId, price.Currency, price.MinQuantity, price.UnitPrice));
        Assert.Equal(TestDays.Of("2026-01-01"), price.ValidFrom);
        Assert.Null(price.ValidTo);
    }

    [Fact]
    public void New_RejectsInvalidFigures()
    {
        var from = TestDays.Of("2026-01-01");

        Assert.Throws<ArgumentException>(() => new SupplierPriceList(Guid.Empty, "EUR", 1m, 1m, from, null));
        Assert.Throws<ArgumentException>(() => new SupplierPriceList(Guid.NewGuid(), " ", 1m, 1m, from, null));
        Assert.Throws<ArgumentOutOfRangeException>(() => new SupplierPriceList(Guid.NewGuid(), "EU", 1m, 1m, from, null));
        Assert.Throws<ArgumentOutOfRangeException>(() => new SupplierPriceList(Guid.NewGuid(), "EUR", 0m, 1m, from, null));
        Assert.Throws<ArgumentOutOfRangeException>(() => new SupplierPriceList(Guid.NewGuid(), "EUR", 1m, -0.5m, from, null));
        Assert.Throws<ArgumentOutOfRangeException>(() => new SupplierPriceList(Guid.NewGuid(), "EUR", 1m, 1m, from, TestDays.Of("2025-12-31")));
    }

    [Fact]
    public void AssignTenant_StampsTheTenant()
    {
        var price = new SupplierPriceList(Guid.NewGuid(), "EUR", 1m, 1m, TestDays.Of("2026-01-01"), null);
        var tenant = Guid.NewGuid();

        price.AssignTenant(tenant);

        Assert.Equal(tenant, price.TenantId);
    }

    [Theory]
    [InlineData("2025-12-31", false)]
    [InlineData("2026-01-01", true)]
    [InlineData("2026-06-30", true)]
    [InlineData("2026-12-31", true)]
    [InlineData("2027-01-01", false)]
    public void IsValidOn_ChecksTheBoundsInclusively(string day, bool expected)
    {
        var price = new SupplierPriceList(Guid.NewGuid(), "EUR", 1m, 1m, TestDays.Of("2026-01-01"), TestDays.Of("2026-12-31"));

        Assert.Equal(expected, price.IsValidOn(TestDays.Of(day)));
    }

    [Fact]
    public void IsValidOn_AnOpenEndedPriceNeverExpires()
    {
        var price = new SupplierPriceList(Guid.NewGuid(), "EUR", 1m, 1m, TestDays.Of("2026-01-01"), null);

        Assert.True(price.IsValidOn(TestDays.Of("2099-01-01")));
        Assert.False(price.IsValidOn(TestDays.Of("2025-01-01")));
    }

    [Theory]
    [InlineData("2026-12-31", "2027-06-30", true)]
    [InlineData("2027-01-01", "2027-06-30", false)]
    [InlineData("2025-01-01", "2025-12-31", false)]
    [InlineData("2025-01-01", "2026-01-01", true)]
    [InlineData("2026-06-01", null, true)]
    public void OverlapsPeriod_DetectsASharedDay(string from, string? to, bool expected)
    {
        var price = new SupplierPriceList(Guid.NewGuid(), "EUR", 1m, 1m, TestDays.Of("2026-01-01"), TestDays.Of("2026-12-31"));

        Assert.Equal(expected, price.OverlapsPeriod(TestDays.Of(from), to is null ? null : TestDays.Of(to)));
    }

    [Fact]
    public void OverlapsPeriod_AnOpenEndedPriceOverlapsEverythingAfterItsStart()
    {
        var price = new SupplierPriceList(Guid.NewGuid(), "EUR", 1m, 1m, TestDays.Of("2026-01-01"), null);

        Assert.True(price.OverlapsPeriod(TestDays.Of("2030-01-01"), TestDays.Of("2030-02-01")));
        Assert.False(price.OverlapsPeriod(TestDays.Of("2025-01-01"), TestDays.Of("2025-12-31")));
    }
}
