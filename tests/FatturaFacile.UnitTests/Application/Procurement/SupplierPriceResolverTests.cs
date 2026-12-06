// <copyright file="SupplierPriceResolverTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Catalogs;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class SupplierPriceResolverTests
{
    [Fact]
    public void Resolve_TakesTheHighestQuantityBreakNotAboveTheQuantity()
    {
        var prices = new[] { Price(10m), Price(9m, 10m), Price(8m, 100m) };

        var small = SupplierPriceResolver.Resolve(prices, 5m, TestDays.Of("2026-06-01"));
        var medium = SupplierPriceResolver.Resolve(prices, 10m, TestDays.Of("2026-06-01"));
        var large = SupplierPriceResolver.Resolve(prices, 1000m, TestDays.Of("2026-06-01"));

        Assert.Equal((10m, 9m, 8m), (small!.UnitPrice, medium!.UnitPrice, large!.UnitPrice));
    }

    [Fact]
    public void Resolve_IgnoresPricesThatAreNotValidOnTheDay()
    {
        var prices = new[] { Price(10m, from: "2026-01-01", to: "2026-03-31"), Price(12m, from: "2026-04-01") };

        var march = SupplierPriceResolver.Resolve(prices, 1m, TestDays.Of("2026-03-31"));
        var april = SupplierPriceResolver.Resolve(prices, 1m, TestDays.Of("2026-04-01"));
        var before = SupplierPriceResolver.Resolve(prices, 1m, TestDays.Of("2025-12-31"));

        Assert.Equal((10m, 12m), (march!.UnitPrice, april!.UnitPrice));
        Assert.Null(before);
    }

    [Fact]
    public void Resolve_AQuantityBelowEveryBreakFindsNothing() =>
        Assert.Null(SupplierPriceResolver.Resolve([Price(9m, 10m)], 5m, TestDays.Of("2026-06-01")));

    [Fact]
    public void Resolve_ATieOnTheBreakGoesToTheLatestStart()
    {
        var prices = new[] { Price(10m, from: "2026-01-01"), Price(11m, from: "2026-05-01", currency: "CHF") };

        var price = SupplierPriceResolver.Resolve(prices, 1m, TestDays.Of("2026-06-01"));

        Assert.Equal(11m, price!.UnitPrice);
    }

    [Fact]
    public void HasOverlap_NeedsTheSameCurrencyBreakAndASharedDay()
    {
        var existing = new[] { Price(10m, 5m, "2026-01-01", "2026-06-30") };

        Assert.True(SupplierPriceResolver.HasOverlap(existing, "EUR", 5m, TestDays.Of("2026-06-30"), null));
        Assert.True(SupplierPriceResolver.HasOverlap(existing, "EUR", 5.00001m, TestDays.Of("2026-02-01"), TestDays.Of("2026-03-01")));
        Assert.False(SupplierPriceResolver.HasOverlap(existing, "EUR", 5m, TestDays.Of("2026-07-01"), null));
        Assert.False(SupplierPriceResolver.HasOverlap(existing, "CHF", 5m, TestDays.Of("2026-02-01"), null));
        Assert.False(SupplierPriceResolver.HasOverlap(existing, "EUR", 6m, TestDays.Of("2026-02-01"), null));
    }

    private static SupplierPriceList Price(decimal unit, decimal min = 1m, string from = "2026-01-01", string? to = null, string currency = "EUR") =>
        new(Guid.NewGuid(), currency, min, unit, TestDays.Of(from), to is null ? null : TestDays.Of(to));
}
