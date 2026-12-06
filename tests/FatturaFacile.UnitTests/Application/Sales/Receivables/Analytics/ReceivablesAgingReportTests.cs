// <copyright file="ReceivablesAgingReportTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Receivables.Analytics;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Receivables.Analytics;

public sealed class ReceivablesAgingReportTests
{
    private static readonly DateOnly Today = ReceivablesAnalyticsHarness.Today;

    private readonly ReceivablesAnalyticsHarness _harness = new();
    private readonly Guid _acme;
    private readonly Guid _beta;
    private readonly Guid _ghost = Guid.NewGuid();

    public ReceivablesAgingReportTests()
    {
        _acme = _harness.AddCustomer("Acme").Id;
        _beta = _harness.AddCustomer("Beta").Id;
    }

    [Theory]
    [InlineData(-5, "current")]
    [InlineData(0, "current")]
    [InlineData(1, "days_1_30")]
    [InlineData(30, "days_1_30")]
    [InlineData(31, "days_31_60")]
    [InlineData(60, "days_31_60")]
    [InlineData(61, "days_61_90")]
    [InlineData(90, "days_61_90")]
    [InlineData(91, "over_90")]
    [InlineData(4000, "over_90")]
    public void Bucket_OfTheDaysPastDue(int days, string bucket) =>
        Assert.Equal(bucket, AgingReportBucket.Of(days));

    [Fact]
    public async Task Handle_NullRequestThrowsAndAnEmptyTenantHasNothing()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.AgingReportHandler().Handle(null!, CancellationToken.None));

        var report = await _harness.AgingReportHandler().Handle(new GetReceivablesAgingReportQuery(), CancellationToken.None);

        Assert.Equal(Today, report.AsOf);
        Assert.Empty(report.Customers);
        Assert.Empty(report.Totals);
    }

    [Fact]
    public async Task Report_GroupsTheOpenInstallmentsByCustomerAndCurrency()
    {
        SeedInvoices();

        var report = await _harness.AgingReportHandler().Handle(new GetReceivablesAgingReportQuery(), CancellationToken.None);

        Assert.Equal(["Beta", "Acme", "Acme", null], report.Customers.Select(c => c.CustomerName));
        Assert.Equal([1000m, 300m, 260m, 5m], report.Customers.Select(c => c.TotalOpen));
        Assert.Equal(["EUR", "CHF", "EUR", "EUR"], report.Customers.Select(c => c.Currency));
        var acme = report.Customers[2];
        Assert.Equal(_acme, acme.CustomerId);
        Assert.Equal((90m, 70m, 100m, 0m, 0m), (acme.Current, acme.Days1To30, acme.Days31To60, acme.Days61To90, acme.Over90));
        Assert.Equal(["INV-A1", "INV-A2", "INV-A2", "INV-A4"], acme.Documents.Select(d => d.InvoiceNumber));
        Assert.Equal([1, 1, 2, 1], acme.Documents.Select(d => d.Installment));
        Assert.Equal([100m, 70m, 80m, 10m], acme.Documents.Select(d => d.OpenAmount));
        Assert.Equal([45, 5, 0, 0], acme.Documents.Select(d => d.DaysPastDue));
        Assert.Equal(["days_31_60", "days_1_30", "current", "current"], acme.Documents.Select(d => d.Bucket));
        Assert.Equal([Today.AddDays(-45), Today.AddDays(-5), Today.AddDays(10), null], acme.Documents.Select(d => d.DueDate));
        var chf = report.Customers[1];
        Assert.Equal((300m, 0m), (chf.Over90, chf.Current));
        Assert.Equal(["over_90"], chf.Documents.Select(d => d.Bucket));
    }

    [Fact]
    public async Task Report_TotalsTheCurrenciesInOrderOfAppearance()
    {
        SeedInvoices();

        var report = await _harness.AgingReportHandler().Handle(new GetReceivablesAgingReportQuery(), CancellationToken.None);

        Assert.Equal(["CHF", "EUR"], report.Totals.Select(t => t.Currency));
        var chf = report.Totals[0];
        Assert.Equal((0m, 0m, 0m, 0m, 300m, 300m), (chf.Current, chf.Days1To30, chf.Days31To60, chf.Days61To90, chf.Over90, chf.TotalOpen));
        var eur = report.Totals[1];
        Assert.Equal((90m, 1075m, 100m, 0m, 0m, 1265m), (eur.Current, eur.Days1To30, eur.Days31To60, eur.Days61To90, eur.Over90, eur.TotalOpen));
    }

    [Fact]
    public async Task Report_LeavesOutWhatIsNotAReceivableOfTheDay()
    {
        SeedInvoices();
        AddExcluded();

        var report = await _harness.AgingReportHandler().Handle(new GetReceivablesAgingReportQuery(Today.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture)), CancellationToken.None);

        Assert.Equal(1265m + 300m, report.Totals.Sum(t => t.TotalOpen));
        Assert.DoesNotContain(report.Customers.SelectMany(c => c.Documents), d => d.InvoiceNumber.StartsWith("X-", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Report_AsOfAnEarlierDay_ExcludesLaterInvoicesAndAgesTheRest()
    {
        SeedInvoices();

        var report = await _harness.AgingReportHandler().Handle(new GetReceivablesAgingReportQuery(Today.AddDays(-60).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture)), CancellationToken.None);

        Assert.Equal(Today.AddDays(-60), report.AsOf);
        Assert.Equal(["CHF", "EUR"], report.Totals.Select(t => t.Currency));
        var chf = Assert.Single(report.Customers, c => string.Equals(c.Currency, "CHF", StringComparison.Ordinal));
        Assert.Equal((60, "days_31_60"), (chf.Documents[0].DaysPastDue, chf.Documents[0].Bucket));
        var eur = Assert.Single(report.Customers, c => string.Equals(c.Currency, "EUR", StringComparison.Ordinal));
        Assert.Equal((100m, 0m), (eur.Current, eur.TotalOpen - eur.Current));
        Assert.Equal(("INV-A1", 0), (eur.Documents[0].InvoiceNumber, eur.Documents[0].DaysPastDue));
    }

    [Fact]
    public async Task Report_CanBeRestrictedToACustomer()
    {
        SeedInvoices();

        var report = await _harness.AgingReportHandler().Handle(new GetReceivablesAgingReportQuery(CustomerId: _beta), CancellationToken.None);

        Assert.Equal(_beta, Assert.Single(report.Customers).CustomerId);
        Assert.Equal(1000m, Assert.Single(report.Totals).TotalOpen);
    }

    [Fact]
    public async Task Report_DropsTheCustomersWhoseInstallmentsAreAllSettled()
    {
        var paid = _harness.AddInvoice(_acme, "INV-PAID", gross: 100m, tax: 0m);
        paid.ApplyCollected(100m);

        var report = await _harness.AgingReport.BuildAsync(Today, customerId: null, CancellationToken.None);

        Assert.Empty(report.Customers);
        Assert.Empty(report.Totals);
    }

    private static DateOnly Ago(int days) => Today.AddDays(-days);

    private void SeedInvoices()
    {
        _ = _harness.AddInvoice(_acme, "INV-A3", gross: 300m, tax: 0m, date: Ago(200), dueDate: Ago(120), currency: "CHF");
        _ = _harness.AddInvoice(_acme, "INV-A1", gross: 100m, tax: 0m, date: Ago(100), dueDate: Ago(45));
        _ = _harness.AddInvoice(_beta, "INV-B1", gross: 1000m, tax: 0m, date: Ago(50), dueDate: Ago(20));
        var split = _harness.AddInvoice(_acme, "INV-A2", gross: 200m, tax: 0m, date: Ago(40), dueDate: Ago(5));
        split.ApplyCollected(50m);
        _harness.Receivables.Installments.Items.Add(new InvoiceInstallment(split.Id, 1, Ago(5), 120m));
        _harness.Receivables.Installments.Items.Add(new InvoiceInstallment(split.Id, 2, Today.AddDays(10), 80m));
        var open = _harness.AddInvoice(_acme, "INV-A4", gross: 10m, tax: 0m, date: Ago(30));
        open.SetDueDate(null);
        _ = _harness.AddInvoice(_ghost, "INV-G1", gross: 5m, tax: 0m, date: Ago(20), dueDate: Ago(1));
    }

    private void AddExcluded()
    {
        _ = _harness.AddInvoice(_acme, "X-CN", InvoiceTypes.CreditNote, gross: 500m, tax: 0m, date: Ago(10));
        _ = _harness.AddInvoice(_acme, "X-PRO", InvoiceTypes.Proforma, gross: 500m, tax: 0m, date: Ago(10));
        var self = _harness.AddInvoice(_acme, "X-SELF", gross: 500m, tax: 0m, date: Ago(10));
        self.MarkSelfInvoice("TD17", Guid.NewGuid(), null);
        var paid = _harness.AddInvoice(_acme, "X-PAID", gross: 500m, tax: 0m, date: Ago(10));
        paid.ApplyCollected(500m);
        _ = _harness.AddInvoice(_acme, "X-DRAFT", status: InvoiceStatuses.Draft, gross: 500m, tax: 0m, date: Ago(10));
        _ = _harness.AddInvoice(_acme, "X-APPROVED", status: InvoiceStatuses.Approved, gross: 500m, tax: 0m, date: Ago(10));
        _ = _harness.AddInvoice(_acme, "X-FUTURE", gross: 500m, tax: 0m, date: Today.AddDays(1), dueDate: Today.AddDays(30));
    }
}
