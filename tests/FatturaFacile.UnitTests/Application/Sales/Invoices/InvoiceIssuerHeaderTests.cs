// <copyright file="InvoiceIssuerHeaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

public sealed class InvoiceIssuerHeaderTests
{
    private readonly InvoiceHarness _invoices = new();

    [Fact]
    public async Task HeaderDates_DefaultToTodayAndThirtyDaysLater()
    {
        var (date, due) = await _invoices.Issuer.HeaderDatesAsync(BillingOverrides.None, CancellationToken.None);

        Assert.Equal((SalesFixtures.Today, SalesFixtures.Today.AddDays(30)), (date, due));
    }

    [Fact]
    public async Task HeaderDates_TakeWhatTheCallerStated()
    {
        var overrides = new BillingOverrides
        {
            Date = new Optional<DateOnly?>(new DateOnly(2026, 7, 1)),
            DueDate = new Optional<DateOnly?>(new DateOnly(2026, 8, 31)),
        };

        var (date, due) = await _invoices.Issuer.HeaderDatesAsync(overrides, CancellationToken.None);

        Assert.Equal((new DateOnly(2026, 7, 1), new DateOnly(2026, 8, 31)), (date, due));
    }

    [Fact]
    public async Task HeaderDates_ANullDateFallsBackToTheDefault()
    {
        var overrides = new BillingOverrides { Date = new Optional<DateOnly?>(null), DueDate = new Optional<DateOnly?>(null) };

        var (date, due) = await _invoices.Issuer.HeaderDatesAsync(overrides, CancellationToken.None);

        Assert.Equal((SalesFixtures.Today, SalesFixtures.Today.AddDays(30)), (date, due));
    }

    [Fact]
    public async Task HeaderDates_NullOverrides_Throw() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _invoices.Issuer.HeaderDatesAsync(null!, CancellationToken.None));

    [Fact]
    public async Task EnsureRate_ChecksTheRateWithoutIssuingAnything()
    {
        _ = _invoices.AddRate("CHF", "EUR", SalesFixtures.Today, 1.05m);

        await _invoices.Issuer.EnsureRateAsync("CHF", SalesFixtures.Today, CancellationToken.None);
        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _invoices.Issuer.EnsureRateAsync("USD", SalesFixtures.Today, CancellationToken.None));

        Assert.Equal(InvoiceExchangeRateFreezer.MissingCode, error.Code);
        Assert.Empty(_invoices.Invoices.Added);
    }
}
