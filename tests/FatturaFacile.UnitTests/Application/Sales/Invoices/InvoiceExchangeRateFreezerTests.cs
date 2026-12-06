// <copyright file="InvoiceExchangeRateFreezerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

public sealed class InvoiceExchangeRateFreezerTests
{
    private static readonly DateOnly Day = new(2026, 6, 15);

    private readonly InvoiceHarness _invoices = new();

    [Fact]
    public async Task Freeze_AStatedRateIsKept()
    {
        var invoice = Create("CHF");
        invoice.SetExchangeRate(1.2m, InvoiceExchangeRateSources.Document);

        await _invoices.Rates.FreezeAsync(invoice, CancellationToken.None);

        Assert.Equal((1.2m, InvoiceExchangeRateSources.Document), (invoice.ExchangeRate, invoice.ExchangeRateSource));
        Assert.Null(invoice.ExchangeRateDate);
    }

    [Fact]
    public async Task Freeze_TheAccountingCurrencyHasARateOfOne()
    {
        var invoice = Create("EUR");

        await _invoices.Rates.FreezeAsync(invoice, CancellationToken.None);

        Assert.Equal((1m, InvoiceExchangeRateSources.AccountingCurrency, Day), (invoice.ExchangeRate, invoice.ExchangeRateSource, invoice.ExchangeRateDate));
    }

    [Fact]
    public async Task Freeze_UsesTheAccountingCurrencyOfTheTenant()
    {
        var tenant = AddTenant("CHF");
        var invoice = Create("CHF");

        await FreezerOf(tenant.Id).FreezeAsync(invoice, CancellationToken.None);

        Assert.Equal((1m, InvoiceExchangeRateSources.AccountingCurrency), (invoice.ExchangeRate, invoice.ExchangeRateSource));
    }

    [Fact]
    public async Task Freeze_WithoutATenantTheAccountingCurrencyIsTheEuro()
    {
        var invoice = Create("EUR");

        await FreezerOf(null).FreezeAsync(invoice, CancellationToken.None);

        Assert.Equal(InvoiceExchangeRateSources.AccountingCurrency, invoice.ExchangeRateSource);
    }

    [Fact]
    public async Task Freeze_ADirectRateIsTakenFromTheService()
    {
        _ = _invoices.AddRate("CHF", "EUR", Day, 1.05m);
        var invoice = Create("CHF");

        await _invoices.Rates.FreezeAsync(invoice, CancellationToken.None);

        Assert.Equal((1.05m, InvoiceExchangeRateSources.Service, Day), (invoice.ExchangeRate, invoice.ExchangeRateSource, invoice.ExchangeRateDate));
    }

    [Fact]
    public async Task Freeze_TakesTheLatestRateOnOrBeforeTheDate()
    {
        _ = _invoices.AddRate("CHF", "EUR", Day.AddDays(-4), 1.01m);
        _ = _invoices.AddRate("CHF", "EUR", Day.AddDays(-2), 1.02m);
        _ = _invoices.AddRate("CHF", "EUR", Day.AddDays(1), 1.09m);
        var invoice = Create("CHF");

        await _invoices.Rates.FreezeAsync(invoice, CancellationToken.None);

        Assert.Equal((1.02m, Day.AddDays(-2)), (invoice.ExchangeRate, invoice.ExchangeRateDate));
    }

    [Fact]
    public async Task Freeze_TheWindowIsFiveDays()
    {
        _ = _invoices.AddRate("CHF", "EUR", Day.AddDays(-InvoiceExchangeRateFreezer.WindowDays), 1.03m);
        var inside = Create("CHF");
        var outside = Create("CHF", Day.AddDays(1));

        await _invoices.Rates.FreezeAsync(inside, CancellationToken.None);
        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _invoices.Rates.FreezeAsync(outside, CancellationToken.None));

        Assert.Equal(1.03m, inside.ExchangeRate);
        Assert.Equal(InvoiceExchangeRateFreezer.MissingCode, error.Code);
    }

    [Fact]
    public async Task Freeze_AnInverseRateIsInverted()
    {
        _ = _invoices.AddRate("EUR", "CHF", Day, 0.95m);
        var invoice = Create("CHF");

        await _invoices.Rates.FreezeAsync(invoice, CancellationToken.None);

        Assert.Equal((1.052632m, InvoiceExchangeRateSources.Service), (invoice.ExchangeRate, invoice.ExchangeRateSource));
    }

    [Fact]
    public async Task Freeze_AnInverseRateTooBigToBeInvertedIsMissing()
    {
        _ = _invoices.AddRate("EUR", "CHF", Day, 3_000_000m);

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _invoices.Rates.FreezeAsync(Create("CHF"), CancellationToken.None));

        Assert.Equal(InvoiceExchangeRateFreezer.MissingCode, error.Code);
    }

    [Fact]
    public async Task Freeze_ACrossRateGoesThroughTheEuro()
    {
        var tenant = AddTenant("CHF");
        _ = _invoices.AddRate("USD", "EUR", Day.AddDays(-1), 0.9m);
        _ = _invoices.AddRate("EUR", "CHF", Day.AddDays(-3), 2m);
        var invoice = Create("USD");

        await FreezerOf(tenant.Id).FreezeAsync(invoice, CancellationToken.None);

        Assert.Equal((1.8m, InvoiceExchangeRateSources.Service, Day.AddDays(-3)), (invoice.ExchangeRate, invoice.ExchangeRateSource, invoice.ExchangeRateDate));
    }

    [Fact]
    public async Task Freeze_ACrossRateCanUseInverseLegsAndTakesTheOlderDate()
    {
        var tenant = AddTenant("CHF");
        _ = _invoices.AddRate("EUR", "USD", Day.AddDays(-4), 1.25m);
        _ = _invoices.AddRate("CHF", "EUR", Day.AddDays(-1), 0.5m);
        var invoice = Create("USD");

        await FreezerOf(tenant.Id).FreezeAsync(invoice, CancellationToken.None);

        Assert.Equal((1.6m, Day.AddDays(-4)), (invoice.ExchangeRate, invoice.ExchangeRateDate));
    }

    [Fact]
    public async Task Freeze_ACrossRateWithOnlyTheFirstLegIsMissing()
    {
        var tenant = AddTenant("CHF");
        _ = _invoices.AddRate("USD", "EUR", Day, 0.9m);

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => FreezerOf(tenant.Id).FreezeAsync(Create("USD"), CancellationToken.None));

        Assert.Equal(InvoiceExchangeRateFreezer.MissingCode, error.Code);
    }

    [Fact]
    public async Task Freeze_ACrossRateThatRoundsToZeroIsMissing()
    {
        var tenant = AddTenant("CHF");
        _ = _invoices.AddRate("USD", "EUR", Day, 0.000001m);
        _ = _invoices.AddRate("EUR", "CHF", Day, 0.1m);

        await Assert.ThrowsAsync<BusinessRuleViolationException>(() => FreezerOf(tenant.Id).FreezeAsync(Create("USD"), CancellationToken.None));
    }

    [Fact]
    public async Task Freeze_WithoutAnyRateTheErrorNamesTheCurrencies()
    {
        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _invoices.Rates.FreezeAsync(Create("CHF"), CancellationToken.None));

        Assert.Equal(InvoiceExchangeRateFreezer.MissingCode, error.Code);
        Assert.Contains("CHF/EUR", error.Message, StringComparison.Ordinal);
        Assert.Contains("2026-06-15", error.Message, StringComparison.Ordinal);
        Assert.Equal("CHF", error.Parameters["currency"]);
        Assert.Equal("EUR", error.Parameters["accounting_currency"]);
        Assert.Equal(Day, error.Parameters["date"]);
    }

    [Fact]
    public async Task Freeze_NullInvoice_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _invoices.Rates.FreezeAsync(null!, CancellationToken.None));

    [Fact]
    public async Task Resolve_NormalisesTheCurrencyAndReturnsTheRate()
    {
        _ = _invoices.AddRate("CHF", "EUR", Day, 1.05m);

        var frozen = await _invoices.Rates.ResolveAsync(" chf ", Day, CancellationToken.None);

        Assert.Equal(new FrozenRate(1.05m, InvoiceExchangeRateSources.Service, Day), frozen);
    }

    [Fact]
    public async Task Resolve_TheAccountingCurrencyIsOne()
    {
        var frozen = await _invoices.Rates.ResolveAsync("EUR", Day, CancellationToken.None);

        Assert.Equal(new FrozenRate(1m, InvoiceExchangeRateSources.AccountingCurrency, Day), frozen);
    }

    [Fact]
    public async Task Resolve_AMissingRateIsRefused() =>
        await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _invoices.Rates.ResolveAsync("JPY", Day, CancellationToken.None));

    [Theory]
    [InlineData(null)]
    [InlineData(" ")]
    public async Task Resolve_ABlankCurrency_Throws(string? currency) =>
        await Assert.ThrowsAnyAsync<ArgumentException>(() => _invoices.Rates.ResolveAsync(currency!, Day, CancellationToken.None));

    private static Invoice Create(string currency, DateOnly? date = null) =>
        new(Guid.NewGuid(), "INV-1", InvoiceTypes.Standard, date ?? Day, currency);

    private Tenant AddTenant(string accountingCurrency)
    {
        var tenant = new Tenant("Acme", "Acme SA", "CH", accountingCurrency);
        _invoices.Tenants.Items.Add(tenant);
        return tenant;
    }

    private InvoiceExchangeRateFreezer FreezerOf(Guid? tenantId)
    {
        var provider = new Mock<ITenantProvider>();
        provider.SetupGet(p => p.TenantId).Returns(tenantId);
        return new InvoiceExchangeRateFreezer(_invoices.Tenants, provider.Object, _invoices.ExchangeRates);
    }
}
