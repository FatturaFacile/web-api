// <copyright file="ExchangeRateTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Settings;

namespace FatturaFacile.UnitTests.Domain.Settings;

public sealed class ExchangeRateTests
{
    private static readonly DateOnly Day = new(2026, 12, 4);

    [Fact]
    public void Constructor_NormalizesTheCurrenciesAndRoundsTheRate()
    {
        var rate = new ExchangeRate(" eur ", "chf", Day, 0.93456789m);

        Assert.Equal("EUR", rate.Source);
        Assert.Equal("CHF", rate.Target);
        Assert.Equal(Day, rate.EffectiveDate);
        Assert.Equal(0.934568m, rate.Rate);
        Assert.Equal("mid", rate.RateType);
        Assert.Equal("manual", rate.RateSource);
        Assert.False(rate.IsDerived);
        Assert.Equal(1, rate.Version);
        Assert.Null(rate.SupersededBy);
        Assert.Null(rate.Reason);
        Assert.Null(rate.ContractReference);
        Assert.Null(rate.TenantId);
    }

    [Theory]
    [InlineData("EU", "CHF")]
    [InlineData("EUR", "CHFF")]
    [InlineData(null, "CHF")]
    [InlineData("EUR", null)]
    public void Constructor_RejectsAnInvalidCurrency(string? source, string? target) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new ExchangeRate(source!, target!, Day, 1m));

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_RejectsANonPositiveRate(int rate) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new ExchangeRate("EUR", "USD", Day, rate));

    [Fact]
    public void ChangeRate_ReplacesTheValueWithTheSameRules()
    {
        var rate = new ExchangeRate("EUR", "USD", Day, 1.05m);

        rate.ChangeRate(1.0600004m);

        Assert.Equal(1.06m, rate.Rate);
        Assert.Throws<ArgumentOutOfRangeException>(() => rate.ChangeRate(0m));
    }

    [Fact]
    public void AssignTenant_SetsTheTenant()
    {
        var rate = new ExchangeRate("EUR", "USD", Day, 1m);
        var tenant = Guid.CreateVersion7();

        rate.AssignTenant(tenant);

        Assert.Equal(tenant, rate.TenantId);
    }
}
