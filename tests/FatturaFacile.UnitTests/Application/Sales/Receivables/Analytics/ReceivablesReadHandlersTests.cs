// <copyright file="ReceivablesReadHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Receivables.Analytics;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Receivables.Analytics;

public sealed class ReceivablesReadHandlersTests
{
    private readonly ReceivablesAnalyticsHarness _harness = new();
    private readonly Guid _acme;
    private readonly Guid _beta;

    public ReceivablesReadHandlersTests()
    {
        _acme = _harness.AddCustomer("Acme").Id;
        _beta = _harness.AddCustomer("Beta").Id;
    }

    [Fact]
    public async Task Handlers_RejectANullRequest()
    {
        var calls = new Func<Task>[]
        {
            async () => _ = await _harness.DashboardHandler().Handle(null!, CancellationToken.None),
            async () => _ = await _harness.AgingHandler().Handle(null!, CancellationToken.None),
            async () => _ = await _harness.DsoHandler().Handle(null!, CancellationToken.None),
            async () => _ = await _harness.ProvisionHandler().Handle(null!, CancellationToken.None),
            async () => _ = await _harness.PostingsHandler().Handle(null!, CancellationToken.None),
            async () => _ = await _harness.AgingReportHandler().Handle(null!, CancellationToken.None),
            async () => _ = await _harness.RegisterHandler().Handle(null!, CancellationToken.None),
        };

        var errors = await Task.WhenAll(calls.Select(Assert.ThrowsAsync<ArgumentNullException>));

        Assert.Equal(calls.Length, errors.Length);
    }

    [Fact]
    public async Task Aging_BucketsTheOpenItemsOfTheDefaultCurrency()
    {
        SeedItems();

        var aging = await _harness.AgingHandler().Handle(new GetReceivablesAgingQuery(), CancellationToken.None);

        Assert.Equal((ReceivablesAnalyticsHarness.Today, "EUR"), (aging.AsOf, aging.Currency));
        Assert.Equal(["EUR", "USD"], aging.AvailableCurrencies);
        Assert.Equal(["current", "1_30", "31_60", "61_90", "91_120", "121_plus"], aging.Buckets.Select(b => b.Key));
        Assert.Equal("100.00", aging.Totals["current"]);
        Assert.Equal("50.00", aging.Totals["1_30"]);
        Assert.Equal("30.00", aging.Totals["31_60"]);
        Assert.Equal("0.00", aging.Totals["61_90"]);
        Assert.Equal("200.00", aging.Totals["91_120"]);
        Assert.Equal((380m, 280m, 200m), (aging.TotalOpen, aging.TotalOverdue, aging.Over90));
        Assert.Equal(["Acme", "Beta"], aging.Customers.Select(c => c.CustomerName));
        _harness.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Aging_CanBeRestrictedToACustomerAndToACurrency()
    {
        SeedItems();

        var beta = await _harness.AgingHandler().Handle(new GetReceivablesAgingQuery(_beta), CancellationToken.None);
        var usd = await _harness.AgingHandler().Handle(new GetReceivablesAgingQuery(Currency: " usd "), CancellationToken.None);

        Assert.Equal(30m, beta.TotalOpen);
        Assert.Equal(_beta, Assert.Single(beta.Customers).CustomerId);
        Assert.Equal(("USD", 999m), (usd.Currency, usd.TotalOpen));
    }

    [Fact]
    public async Task Aging_WithoutOpenItems_IsEmpty()
    {
        var aging = await _harness.AgingHandler().Handle(new GetReceivablesAgingQuery(), CancellationToken.None);

        Assert.Equal((0m, 0m, 0m), (aging.TotalOpen, aging.TotalOverdue, aging.Over90));
        Assert.Empty(aging.Customers);
        Assert.Empty(aging.AvailableCurrencies);
    }

    [Fact]
    public async Task Dso_DividesTheOpenReceivablesByTheNetCreditSales()
    {
        _ = _harness.AddInvoice(_acme, "INV-1", gross: 1000m, tax: 0m, date: ReceivablesAnalyticsHarness.Today.AddDays(-10), dueDate: ReceivablesAnalyticsHarness.Today.AddDays(20));
        _ = _harness.AddInvoice(_acme, "CN-1", InvoiceTypes.CreditNote, gross: 200m, tax: 0m, date: ReceivablesAnalyticsHarness.Today.AddDays(-5));
        _ = _harness.AddInvoice(_acme, "PRO-1", InvoiceTypes.Proforma, gross: 5000m, tax: 0m, date: ReceivablesAnalyticsHarness.Today.AddDays(-5));
        _ = _harness.AddInvoice(_acme, "INV-2", status: InvoiceStatuses.Draft, gross: 7000m, tax: 0m, date: ReceivablesAnalyticsHarness.Today.AddDays(-5));

        var dso = await _harness.DsoHandler().Handle(new GetReceivablesDsoQuery(), CancellationToken.None);

        Assert.Equal((ReceivablesAnalyticsHarness.Today, 90, "EUR"), (dso.AsOf, dso.PeriodDays, dso.Currency));
        Assert.Equal((1000m, 800m, "112.50"), (dso.Receivables, dso.CreditSales, dso.Dso));
        _harness.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.AtLeastOnce);
    }

    [Fact]
    public async Task Dso_UsesThePeriodOfTheRequest()
    {
        _ = _harness.AddInvoice(_acme, "INV-1", gross: 1000m, tax: 0m, date: ReceivablesAnalyticsHarness.Today.AddDays(-10), dueDate: ReceivablesAnalyticsHarness.Today.AddDays(20));

        var shortPeriod = await _harness.DsoHandler().Handle(new GetReceivablesDsoQuery(PeriodDays: "5"), CancellationToken.None);
        var longPeriod = await _harness.DsoHandler().Handle(new GetReceivablesDsoQuery(PeriodDays: "30"), CancellationToken.None);

        Assert.Equal((5, 0m), (shortPeriod.PeriodDays, shortPeriod.CreditSales));
        Assert.Null(shortPeriod.Dso);
        Assert.Equal((30, 1000m, "30.00"), (longPeriod.PeriodDays, longPeriod.CreditSales, longPeriod.Dso));
    }

    [Fact]
    public async Task Dso_FallsBackToNinetyDaysWhenThePeriodIsNotANumber()
    {
        var dso = await _harness.DsoHandler().Handle(new GetReceivablesDsoQuery(PeriodDays: "abc"), CancellationToken.None);

        Assert.Equal((90, "0.00"), (dso.PeriodDays, dso.Dso));
    }

    [Fact]
    public async Task Dso_CanBeRestrictedToACustomerAndToACurrency()
    {
        _ = _harness.AddInvoice(_acme, "INV-1", gross: 1000m, tax: 0m, date: ReceivablesAnalyticsHarness.Today.AddDays(-10), dueDate: ReceivablesAnalyticsHarness.Today.AddDays(20));

        var other = await _harness.DsoHandler().Handle(new GetReceivablesDsoQuery(_beta), CancellationToken.None);
        var usd = await _harness.DsoHandler().Handle(new GetReceivablesDsoQuery(Currency: "usd"), CancellationToken.None);

        Assert.Equal((0m, 0m), (other.Receivables, other.CreditSales));
        Assert.Equal(("USD", 0m), (usd.Currency, usd.Receivables));
    }

    [Fact]
    public async Task Provision_AppliesTheDefaultRatesByBucket()
    {
        _ = _harness.AddOpenItem(_acme, 1000m);
        _ = _harness.AddOpenItem(_acme, 200m, 15);
        _ = _harness.AddOpenItem(_acme, 100m, 70);
        _ = _harness.AddOpenItem(_acme, 400m, 200);

        var provision = await _harness.ProvisionHandler().Handle(new GetBadDebtProvisionQuery(), CancellationToken.None);

        Assert.Equal((ReceivablesAnalyticsHarness.Today, "EUR"), (provision.AsOf, provision.Currency));
        Assert.Equal(["current", "1_30", "31_60", "61_90", "91_120", "121_plus"], provision.Lines.Select(l => l.Key));
        Assert.Equal([0.5m, 1m, 5m, 10m, 25m, 50m], provision.Lines.Select(l => l.RatePercent));
        Assert.Equal([5m, 2m, 0m, 10m, 0m, 200m], provision.Lines.Select(l => l.Provision));
        Assert.All(provision.Lines, l => Assert.True(l.IsDefaultRate));
        Assert.Equal(121, provision.Lines[^1].From);
        Assert.Null(provision.Lines[^1].To);
        Assert.Equal((1700m, 217m, 1483m), (provision.TotalOpen, provision.TotalProvision, provision.NetRealizableValue));
        _harness.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Provision_UsesTheStoredRatesAndIgnoresTheInvalidOnes()
    {
        _ = _harness.AddOpenItem(_acme, 200m, 15);
        _ = _harness.AddOpenItem(_acme, 100m, 40);
        _ = _harness.AddRate("1_30", 3m);
        _ = _harness.AddRate("31_60", 150m);
        _ = _harness.AddRate("unknown", 9m);

        var provision = await _harness.ProvisionHandler().Handle(new GetBadDebtProvisionQuery(), CancellationToken.None);

        var custom = provision.Lines.Single(l => string.Equals(l.Key, "1_30", StringComparison.Ordinal));
        var invalid = provision.Lines.Single(l => string.Equals(l.Key, "31_60", StringComparison.Ordinal));
        Assert.Equal((3m, 6m, false), (custom.RatePercent, custom.Provision, custom.IsDefaultRate));
        Assert.Equal((5m, 5m, true), (invalid.RatePercent, invalid.Provision, invalid.IsDefaultRate));
        Assert.Equal(11m, provision.TotalProvision);
    }

    [Fact]
    public async Task Provision_CanBeRestrictedToACustomerAndToACurrency()
    {
        SeedItems();

        var beta = await _harness.ProvisionHandler().Handle(new GetBadDebtProvisionQuery(_beta), CancellationToken.None);
        var usd = await _harness.ProvisionHandler().Handle(new GetBadDebtProvisionQuery(Currency: "USD"), CancellationToken.None);

        Assert.Equal((30m, 1.5m), (beta.TotalOpen, beta.TotalProvision));
        Assert.Equal(("USD", 999m, 5m), (usd.Currency, usd.TotalOpen, usd.TotalProvision));
    }

    [Fact]
    public async Task Provision_FromAging_RejectsANullAging() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Provisions.FromAgingAsync(null!, CancellationToken.None));

    [Fact]
    public async Task Dashboard_SummarizesTheReceivables()
    {
        var gamma = _harness.AddCustomer("Gamma").Id;
        var delta = _harness.AddCustomer("Delta").Id;
        _ = _harness.AddOpenItem(_acme, 600m);
        _ = _harness.AddOpenItem(_acme, 400m, 100);
        _ = _harness.AddOpenItem(_beta, 100m, 40);
        _ = _harness.AddOpenItem(gamma, 50m);
        _ = _harness.AddLimit(_acme, 500m);
        _ = _harness.AddLimit(gamma, 10000m);
        _ = _harness.AddHold(_beta, "Slow payer");
        _ = _harness.AddOverride(delta);
        _ = _harness.AddOverride(delta, ReceivablesAnalyticsHarness.Today.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc).AddYears(2));
        _ = _harness.AddOverride(delta, SalesFixtures.Now.AddDays(-1));
        _ = _harness.AddOverride(delta, revoked: true);

        var dashboard = await _harness.DashboardHandler().Handle(new GetReceivablesDashboardQuery(), CancellationToken.None);

        Assert.Equal((ReceivablesAnalyticsHarness.Today, "EUR"), (dashboard.AsOf, dashboard.Currency));
        Assert.Equal(1150m, dashboard.Aging.TotalOpen);
        var kpis = dashboard.Kpis;
        Assert.Equal((1150m, 1150m, 500m, 400m), (kpis.TotalExposure, kpis.TotalOpen, kpis.OverdueAmount, kpis.Over90));
        Assert.Null(kpis.Dso);
        Assert.Equal((108.25m, 1041.75m), (kpis.BadDebtProvision, kpis.NetRealizableValue));
        Assert.Equal((2, 2), (kpis.BlockedCustomers, kpis.ActiveOverrides));
        Assert.Equal([_acme, _beta], dashboard.Blocked.Select(b => b.CustomerId));
        var acme = dashboard.Blocked[0];
        Assert.Equal((1000m, 500m, "The exposure 1000.00 exceeds the credit limit 500.00."), (acme.Exposure, acme.Limit, acme.Reason));
        var beta = dashboard.Blocked[1];
        Assert.Equal((100m, 0m, "Slow payer"), (beta.Exposure, beta.Limit, beta.Reason));
        _harness.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Dashboard_WithoutData_IsAllZero()
    {
        var dashboard = await _harness.DashboardHandler().Handle(new GetReceivablesDashboardQuery(" chf "), CancellationToken.None);

        Assert.Equal("CHF", dashboard.Currency);
        Assert.Equal((0m, 0m, 0m, 0m), (dashboard.Kpis.TotalExposure, dashboard.Kpis.TotalOpen, dashboard.Kpis.BadDebtProvision, dashboard.Kpis.NetRealizableValue));
        Assert.Equal((0, 0), (dashboard.Kpis.BlockedCustomers, dashboard.Kpis.ActiveOverrides));
        Assert.Empty(dashboard.Blocked);
    }

    [Fact]
    public async Task Dashboard_IgnoresTheLimitsOutOfForceAndTheCustomersWithinTheirLimit()
    {
        _ = _harness.AddOpenItem(_acme, 1000m);
        _ = _harness.AddOpenItem(_beta, 1000m);
        _ = _harness.AddLimit(_acme, 100m, active: false);
        _ = _harness.AddLimit(_beta, 100m, validTo: ReceivablesAnalyticsHarness.Today.AddDays(-1));

        var dashboard = await _harness.DashboardHandler().Handle(new GetReceivablesDashboardQuery(), CancellationToken.None);

        Assert.Empty(dashboard.Blocked);
        Assert.Equal(2000m, dashboard.Kpis.TotalExposure);
    }

    [Fact]
    public async Task Dashboard_CountsACustomerOnceWhenItHasALimitAndAHold()
    {
        _ = _harness.AddOpenItem(_acme, 1000m);
        _ = _harness.AddLimit(_acme, 500m);
        _ = _harness.AddHold(_acme);

        var dashboard = await _harness.DashboardHandler().Handle(new GetReceivablesDashboardQuery(), CancellationToken.None);

        Assert.Equal(_acme, Assert.Single(dashboard.Blocked).CustomerId);
    }

    [Fact]
    public async Task Postings_ListsTheNewestDayFirstAndAtMostOneHundred()
    {
        var today = ReceivablesAnalyticsHarness.Today;
        var older = _harness.AddPosting(today.AddDays(-3), 10m, 0m);
        var sameDayEarly = _harness.AddPosting(today, 20m, 10m, createdAt: SalesFixtures.Now);
        var sameDayLate = _harness.AddPosting(today, 30m, 20m, createdAt: SalesFixtures.Now.AddHours(1));

        var list = await _harness.PostingsHandler().Handle(new ListProvisionPostingsQuery(), CancellationToken.None);

        Assert.Equal([sameDayLate.Id, sameDayEarly.Id, older.Id], list.Select(p => p.Id));
        Assert.Equal((30m, 20m, 10m), (list[0].TotalProvision, list[0].PreviousProvision, list[0].AdjustmentAmount));

        for (var day = 0; day < 120; day++)
        {
            _ = _harness.AddPosting(today.AddDays(-10 - day), 1m, 0m);
        }

        var capped = await _harness.PostingsHandler().Handle(new ListProvisionPostingsQuery(), CancellationToken.None);
        Assert.Equal(ListProvisionPostingsQuery.Limit, capped.Count);
        Assert.Equal(sameDayLate.Id, capped[0].Id);
    }

    [Fact]
    public async Task Postings_ExposeTheBreakdownAsJson()
    {
        var posting = _harness.AddPosting(ReceivablesAnalyticsHarness.Today, 5m, 0m);
        posting.SetBreakdown(/*lang=json,strict*/ "[{\"key\":\"current\"}]");

        var list = await _harness.PostingsHandler().Handle(new ListProvisionPostingsQuery(), CancellationToken.None);

        Assert.Equal("current", Assert.Single(list).Breakdown!.Value[0].GetProperty("key").GetString());
    }

    [Fact]
    public async Task Postings_WithoutPostings_IsEmpty() =>
        Assert.Empty(await _harness.PostingsHandler().Handle(new ListProvisionPostingsQuery(), CancellationToken.None));

    [Fact]
    public async Task BlockedFinder_ReturnsNothingWithoutLimitsAndHolds() =>
        Assert.Empty(await _harness.Blocked.FindAsync(ReceivablesAnalyticsHarness.Today, CancellationToken.None));

    private void SeedItems()
    {
        _ = _harness.AddOpenItem(_acme, 100m);
        _ = _harness.AddOpenItem(_acme, 50m, 15);
        _ = _harness.AddOpenItem(_acme, 200m, 100);
        _ = _harness.AddOpenItem(_beta, 30m, 40);
        _ = _harness.AddOpenItem(_acme, 999m, currency: "USD");
    }
}
