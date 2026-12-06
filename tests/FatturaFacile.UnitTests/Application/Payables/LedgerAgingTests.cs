// <copyright file="LedgerAgingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Payables;
using FatturaFacile.Domain.Payables;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Payables;

public sealed class LedgerAgingTests : IDisposable
{
    private readonly PayablesHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Aging_ReportsTheBucketsTheTotalsAndTheDetailLines()
    {
        await SeedAsync();

        var report = await _harness.Send(new GetLedgerAgingQuery(new PayablesAgingFilter(null, null, null, null, null)));

        Assert.Equal((new DateOnly(2026, 12, 1), "EUR"), (report.AsOf, report.Currency));
        Assert.Equal(["EUR"], report.AvailableCurrencies);
        Assert.Equal(PayablesAgingBucket.Keys, report.Buckets.Select(b => b.Key));
        var summary = report.Summary;
        Assert.Equal(("305.00", "183.00", "12.20", "61.00"), (summary.TotalOpen, summary.TotalOverdue, summary.CreditNotes, summary.HeldTotal));
        Assert.Equal((4, "292.80", "122.00", 2), (summary.ItemsCount, summary.NetTotal, summary.Over90, summary.SuppliersCount));
        Assert.Equal(PayablesAgingBucket.Keys, summary.Buckets.Keys);
        Assert.Equal("122.00", summary.Buckets[PayablesAgingBucket.Current]);
        Assert.Equal("61.00", summary.Buckets[PayablesAgingBucket.Days1To30]);
        Assert.Equal("122.00", summary.Buckets[PayablesAgingBucket.Over90]);
        Assert.Equal(["Acme", "Beta"], report.Suppliers.Select(s => s.SupplierName));
        var acme = report.Suppliers[0];
        Assert.Equal(("244.00", "122.00", "12.20", "0.00"), (acme.TotalOpen, acme.TotalOverdue, acme.CreditNotes, acme.HeldTotal));
        Assert.Equal((3, "231.80", "122.00"), (acme.ItemsCount, acme.NetTotal, acme.Over90));
        Assert.Equal(3, acme.Items.Count);
        var overdue = acme.Items.Single(i => string.Equals(i.DocumentNumber, "A-1", StringComparison.Ordinal));
        Assert.Equal(("invoice", PayablesAgingBucket.Over90, "122.00", "open", false), (overdue.Kind, overdue.Bucket, overdue.Amount, overdue.Status, overdue.OnHold));
        Assert.Equal(new DateOnly(2026, 12, 1).DayNumber - new DateOnly(2026, 4, 5).DayNumber, overdue.DaysPastDue);
        Assert.Equal("credit_note", acme.Items.Single(i => string.Equals(i.DocumentNumber, "CN-1", StringComparison.Ordinal)).Kind);
        var beta = report.Suppliers[1];
        Assert.Equal(("61.00", "61.00", true), (beta.HeldTotal, beta.Buckets[PayablesAgingBucket.Days1To30], beta.Items[0].OnHold));
    }

    [Fact]
    public async Task Aging_WithoutDetail_LeavesTheLinesOut()
    {
        await SeedAsync();

        var report = await _harness.Send(new GetLedgerAgingQuery(new PayablesAgingFilter(null, null, null, "false", null)));
        var detailed = await _harness.Send(new GetLedgerAgingQuery(new PayablesAgingFilter(null, null, null, "1", null)));

        Assert.All(report.Suppliers, s => Assert.Empty(s.Items));
        Assert.Equal(3, report.Suppliers[0].ItemsCount);
        Assert.Equal(3, detailed.Suppliers[0].Items.Count);
    }

    [Fact]
    public async Task Aging_HonoursTheFilters()
    {
        var acme = await SeedAsync();

        var bySupplier = await _harness.Send(new GetLedgerAgingQuery(new PayablesAgingFilter("2026-03-01", acme.ToString("D"), "eur", null, null)));
        var otherCurrency = await _harness.Send(new GetLedgerAgingQuery(new PayablesAgingFilter(null, null, "chf", null, null)));

        Assert.Equal((new DateOnly(2026, 3, 1), "Acme", "0.00"), (bySupplier.AsOf, Assert.Single(bySupplier.Suppliers).SupplierName, bySupplier.Summary.TotalOverdue));
        Assert.Equal(("CHF", "0.00", 0), (otherCurrency.Currency, otherCurrency.Summary.TotalOpen, otherCurrency.Summary.SuppliersCount));
        Assert.Equal(["EUR"], otherCurrency.AvailableCurrencies);
        Assert.Empty(otherCurrency.Suppliers);
    }

    [Fact]
    public async Task Aging_OfASupplierWithoutAName_HasNullNameAndTaxId()
    {
        var supplier = _harness.AddSupplier(string.Empty);
        _ = _harness.AddInvoice(supplier.Id, "N-1", 100m);

        var report = await _harness.Send(new GetLedgerAgingQuery(new PayablesAgingFilter(null, null, null, null, null)));

        var row = Assert.Single(report.Suppliers);
        Assert.Null(row.SupplierName);
        Assert.Null(row.TaxId);
    }

    [Fact]
    public async Task Export_UsesTheSameExporterAsTheAccountingRoutes()
    {
        await SeedAsync();

        var pdf = await _harness.Send(new ExportPayablesAgingQuery(new PayablesAgingFilter(null, null, null, null, null), Spreadsheet: false));
        var xlsx = await _harness.Send(new ExportPayablesAgingQuery(new PayablesAgingFilter(null, null, null, null, "de"), Spreadsheet: true));

        Assert.Equal("aging.pdf", pdf.FileName);
        Assert.Equal("aging.xlsx", xlsx.FileName);
        _harness.Exporter.Verify(e => e.PdfAsync(It.Is<PayablesAgingReport>(r => r.Suppliers.All(s => s.Items.Count > 0)), "en", It.IsAny<CancellationToken>()), Times.Once);
        _harness.Exporter.Verify(e => e.XlsxAsync(It.IsAny<PayablesAgingReport>(), "de", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public void Presenter_RejectsAMissingReport() =>
        Assert.Throws<ArgumentNullException>(() => LedgerAgingPresenter.Map(null!));

    private async Task<Guid> SeedAsync()
    {
        var acme = _harness.AddSupplier("Acme");
        var beta = _harness.AddSupplier("Beta");
        _ = _harness.AddInvoice(acme.Id, "A-1", 100m, due: "2026-04-05");
        _ = _harness.AddInvoice(acme.Id, "A-2", 100m, due: "2027-04-05");
        _ = _harness.AddInvoice(acme.Id, "CN-1", 10m, due: "2026-04-05", documentType: "TD04");
        _ = _harness.AddInvoice(beta.Id, "B-1", 50m, due: "2026-11-20");
        var held = (await _harness.ItemsAsync(PayablesHarness.ItemFilter(search: "B-1"))).Single();
        _ = await _harness.Send(new HoldOpenItemCommand(held.Id, Dispute: false) { Reason = new Optional<string?>("Missing documents") });
        return acme.Id;
    }
}
