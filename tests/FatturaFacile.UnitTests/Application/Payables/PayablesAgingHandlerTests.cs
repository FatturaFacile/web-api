// <copyright file="PayablesAgingHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Payables;
using FatturaFacile.Domain.Payables;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Payables;

public sealed class PayablesAgingHandlerTests : IDisposable
{
    private readonly PayablesHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Aging_BucketsTheOpenInvoicesBySupplier()
    {
        var supplier = _harness.AddSupplier("Acme");
        var other = _harness.AddSupplier("Beta");
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m, due: "2026-04-05");
        _ = _harness.AddInvoice(supplier.Id, "A-2", 100m, due: "2027-04-05");
        _ = _harness.AddInvoice(other.Id, "B-1", 50m, due: "2026-11-20");
        _ = _harness.AddInvoice(other.Id, "B-2", 50m, due: "2026-10-25");
        _ = _harness.AddInvoice(other.Id, "B-3", 50m, due: "2026-09-20");

        var report = await _harness.Send(new GetPayablesAgingQuery(new PayablesAgingFilter(null, null, null, "false", null)));

        Assert.Equal((new DateOnly(2026, 12, 1), "EUR", 427m), (report.AsOf, report.Currency, report.TotalOpen));
        Assert.Equal(["EUR"], report.AvailableCurrencies);
        Assert.Equal(PayablesAgingBucket.Keys, report.Buckets.Select(b => b.Key));
        Assert.Equal(PayablesAgingBucket.Keys, report.Totals.Keys);
        Assert.Equal("122.00", report.Totals[PayablesAgingBucket.Current]);
        Assert.Equal("61.00", report.Totals[PayablesAgingBucket.Days1To30]);
        Assert.Equal("61.00", report.Totals[PayablesAgingBucket.Days31To60]);
        Assert.Equal("61.00", report.Totals[PayablesAgingBucket.Days61To90]);
        Assert.Equal("122.00", report.Totals[PayablesAgingBucket.Over90]);
        Assert.Equal(305m, report.TotalOverdue);
        Assert.Equal(["Acme", "Beta"], report.Suppliers.Select(s => s.SupplierName).Order(StringComparer.Ordinal));
        Assert.Equal(5, report.Suppliers.Sum(s => s.Items));
    }

    [Fact]
    public async Task Aging_HonoursTheFilters()
    {
        var supplier = _harness.AddSupplier("Acme");
        var other = _harness.AddSupplier("Beta");
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        _ = _harness.AddInvoice(other.Id, "B-1", 50m);

        var bySupplier = await _harness.Send(new GetPayablesAgingQuery(new PayablesAgingFilter("2026-03-01", supplier.Id.ToString("D"), "eur", "1", null)));
        var otherCurrency = await _harness.Send(new GetPayablesAgingQuery(new PayablesAgingFilter(null, null, "CHF", null, null)));

        Assert.Equal((new DateOnly(2026, 3, 1), 122m, 0m), (bySupplier.AsOf, bySupplier.TotalOpen, bySupplier.TotalOverdue));
        Assert.Equal("Acme", Assert.Single(bySupplier.Suppliers).SupplierName);
        Assert.Equal(("CHF", 0m), (otherCurrency.Currency, otherCurrency.TotalOpen));
        Assert.Equal(["EUR"], otherCurrency.AvailableCurrencies);
        Assert.Empty(otherCurrency.Suppliers);
    }

    [Theory]
    [InlineData(true, "de-CH", null, "de", true)]
    [InlineData(false, "fr_CH", null, "fr", false)]
    [InlineData(false, "xx", null, "en", false)]
    [InlineData(true, null, null, "en", true)]
    [InlineData(false, "de", "it", "it", false)]
    public async Task Export_RendersWithTheRightFormatAndLanguage(bool spreadsheet, string? userLocale, string? asked, string expectedLocale, bool xlsx)
    {
        var supplier = _harness.AddSupplier("Acme");
        _ = _harness.AddInvoice(supplier.Id, "A-1", 100m);
        _harness.UserLocale = userLocale;

        var file = await _harness.Send(new ExportPayablesAgingQuery(new PayablesAgingFilter(null, null, null, null, asked), spreadsheet));

        Assert.Equal(xlsx ? "aging.xlsx" : "aging.pdf", file.FileName);
        _harness.Exporter.Verify(
            e => e.PdfAsync(It.IsAny<PayablesAgingReport>(), expectedLocale, It.IsAny<CancellationToken>()),
            xlsx ? Times.Never : Times.Once);
        _harness.Exporter.Verify(
            e => e.XlsxAsync(It.IsAny<PayablesAgingReport>(), expectedLocale, It.IsAny<CancellationToken>()),
            xlsx ? Times.Once : Times.Never);
    }
}
