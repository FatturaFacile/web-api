// <copyright file="ExchangeRateResolverTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.Settings;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ExchangeRateResolverTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Theory]
    [InlineData("EUR", "EUR")]
    [InlineData(" eur ", "EUR")]
    [InlineData("", "EUR")]
    [InlineData("CHF", " ")]
    public async Task ResolveAsync_IsOneWhenTheCurrenciesAreTheSameOrMissing(string from, string to)
    {
        AddRate("CHF", "EUR", "2026-01-01", 1.0821m);

        Assert.Equal(1m, await Resolver().ResolveAsync(from, to, CancellationToken.None));
    }

    [Fact]
    public async Task ResolveAsync_TakesTheLatestDirectRate()
    {
        AddRate("CHF", "EUR", "2026-01-01", 1.05m);
        AddRate("CHF", "EUR", "2026-06-01", 1.0821m);
        AddRate("CHF", "EUR", "2026-03-01", 1.07m);
        AddRate("USD", "EUR", "2026-12-01", 0.9m);

        Assert.Equal(1.0821m, await Resolver().ResolveAsync(" chf", "eur ", CancellationToken.None));
    }

    [Fact]
    public async Task ResolveAsync_PrefersTheDirectRateToTheInverseOne()
    {
        AddRate("CHF", "EUR", "2026-01-01", 1.05m);
        AddRate("EUR", "CHF", "2026-12-01", 0.5m);

        Assert.Equal(1.05m, await Resolver().ResolveAsync("CHF", "EUR", CancellationToken.None));
    }

    [Theory]
    [InlineData("0.5", "2.0")]
    [InlineData("3.0", "0.333333")]
    public async Task ResolveAsync_InvertsTheLatestOppositeRateWhenThereIsNoDirectOne(string rate, string expected)
    {
        AddRate("EUR", "CHF", "2026-01-01", 9m);
        AddRate("EUR", "CHF", "2026-06-01", decimal.Parse(rate, CultureInfo.InvariantCulture));

        Assert.Equal(decimal.Parse(expected, CultureInfo.InvariantCulture), await Resolver().ResolveAsync("CHF", "EUR", CancellationToken.None));
    }

    [Fact]
    public async Task ResolveAsync_IsOneWithoutAnyRate()
    {
        AddRate("USD", "EUR", "2026-01-01", 0.9m);

        Assert.Equal(1m, await Resolver().ResolveAsync("CHF", "EUR", CancellationToken.None));
    }

    [Fact]
    public async Task ResolveAsync_RejectsMissingCurrencies()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => Resolver().ResolveAsync(null!, "EUR", CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Resolver().ResolveAsync("CHF", null!, CancellationToken.None));
    }

    private ExchangeRateResolver Resolver() => _harness.Service<ExchangeRateResolver>();

    private void AddRate(string source, string target, string day, decimal rate)
    {
        var effective = DateOnly.ParseExact(day, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        var row = new ExchangeRate(source, target, effective, rate);
        row.AssignTenant(_harness.Tenant);
        _harness.Repository<ExchangeRate>().Items.Add(row);
    }
}
