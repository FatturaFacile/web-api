// <copyright file="ConsolidationRatesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Settings;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ConsolidationRatesTests
{
    private static readonly DateOnly Day = new(2026, 12, 31);

    private readonly InMemoryRepository<ExchangeRate> _rates = new();
    private readonly ConsolidationRates _service;

    public ConsolidationRatesTests()
    {
        var tenant = new Tenant("Acme", "Acme S.r.l.");
        var tenants = new InMemoryRepository<Tenant>(tenant);
        var provider = new Mock<ITenantProvider>();
        _ = provider.SetupGet(p => p.TenantId).Returns(tenant.Id);
        _service = new ConsolidationRates(new InvoiceExchangeRateFreezer(tenants, provider.Object, _rates));
        _rates.Items.Add(new ExchangeRate("USD", "EUR", Day, 0.9m));
        _rates.Items.Add(new ExchangeRate("CHF", "EUR", Day, 1.05m));
    }

    [Theory]
    [InlineData("EUR", "EUR")]
    [InlineData("eur", "EUR")]
    public async Task RateAsync_IsOneForTheSameCurrency(string source, string target) =>
        Assert.Equal(1m, await _service.RateAsync(source, target, Day, CancellationToken.None));

    [Fact]
    public async Task RateAsync_ReadsTheRateIntoTheAccountingCurrency() =>
        Assert.Equal(0.9m, await _service.RateAsync("USD", "EUR", Day, CancellationToken.None));

    [Fact]
    public async Task RateAsync_InvertsTheRateFromTheAccountingCurrency() =>
        Assert.Equal(1.111111m, await _service.RateAsync("EUR", "USD", Day, CancellationToken.None));

    [Fact]
    public async Task RateAsync_CrossesTwoCurrenciesThroughTheAccountingCurrency() =>
        Assert.Equal(1.166667m, await _service.RateAsync("CHF", "USD", Day, CancellationToken.None));

    [Fact]
    public async Task RateAsync_RefusesAMissingRate()
    {
        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _service.RateAsync("GBP", "EUR", Day, CancellationToken.None));

        Assert.Equal(InvoiceExchangeRateFreezer.MissingCode, error.Code);
    }

    [Fact]
    public async Task RateAsync_RejectsNullCurrencies()
    {
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _service.RateAsync(null!, "EUR", Day, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _service.RateAsync("EUR", null!, Day, CancellationToken.None));
    }
}
