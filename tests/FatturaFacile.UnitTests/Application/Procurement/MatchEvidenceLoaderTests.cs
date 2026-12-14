// <copyright file="MatchEvidenceLoaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Procurement.InvoiceMatching;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class MatchEvidenceLoaderTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();
    private readonly InvoiceMatchFixtures _data;

    public MatchEvidenceLoaderTests()
    {
        _data = new InvoiceMatchFixtures(_harness);
    }

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Load_GathersTheOrderLinesTheCatalogueCodesTheReceiptsAndTheClearedInvoices()
    {
        var (supplier, order, line) = _data.AddOrder(10m, 5m);
        var catalog = _harness.AddCatalog(supplier, "PN-9", "Bolt", c => c.SetInternalSku("SKU-9"));
        line.LinkSources(catalog.Id, null);
        _ = _data.AddReceipt(order, line, 4m);
        var (earlier, _) = _data.AddInvoice(supplier);
        _ = _harness.AddMatchLine(_harness.AddMatchRun(earlier, order), line, 2m);
        var (invoice, invoiceLine) = _data.AddInvoice(supplier);

        var evidence = await Loader().LoadAsync(invoice, [invoiceLine], order, CancellationToken.None);

        Assert.Same(invoice, evidence.Invoice);
        Assert.Equal([invoiceLine], evidence.InvoiceLines);
        var orderLine = Assert.Single(evidence.OrderLines);
        Assert.Equal((line.Id, "PN-9", "SKU-9"), (orderLine.Line.Id, orderLine.SupplierPartNumber, orderLine.InternalSku));
        Assert.Null(orderLine.ItemCategory);
        Assert.Equal(4m, evidence.Received[line.Id]);
        Assert.Equal(2m, evidence.PreviouslyInvoiced[line.Id]);
        Assert.Equal(0m, evidence.HeaderInvoiced);
        Assert.Equal(1m, evidence.PriceFactor);
        Assert.NotNull(evidence.Tolerances);
    }

    [Fact]
    public async Task Load_AnOrderLineWithoutACatalogueEntryHasNoCodes()
    {
        var (supplier, order, _) = _data.AddOrder();
        var (invoice, invoiceLine) = _data.AddInvoice(supplier);

        var evidence = await Loader().LoadAsync(invoice, [invoiceLine], order, CancellationToken.None);

        var orderLine = Assert.Single(evidence.OrderLines);
        Assert.Null(orderLine.SupplierPartNumber);
        Assert.Null(orderLine.InternalSku);
        Assert.Null(orderLine.ItemCategory);
    }

    [Fact]
    public async Task Load_ConvertsPricesWithTheAccountingCurrencyOfTheTenant()
    {
        var tenant = _harness.UseTenantRecord("CHF");
        var (supplier, order, _) = _data.AddOrder();
        order.AssignTenant(tenant.Id);
        order.SetExchange(1.25m, null, null);
        var (invoice, invoiceLine) = _data.AddInvoice(supplier);
        invoice.SetKind("TD01", "CHF");

        var evidence = await Loader().LoadAsync(invoice, [invoiceLine], order, CancellationToken.None);

        Assert.Equal(1.25m, evidence.PriceFactor);
    }

    [Theory]
    [InlineData("EUR", null, "EUR", "1", "EUR", "1.0")]
    [InlineData("eur", null, "EUR", "1", "CHF", "1.0")]
    [InlineData("EUR", null, "USD", "1.1", "EUR", "1.1")]
    [InlineData("USD", "1.1", "EUR", "1", "EUR", "0.909091")]
    [InlineData("USD", "1.25", "GBP", "0.8", "EUR", "0.64")]
    public void PriceFactor_ConvertsBetweenTheInvoiceAndTheOrderCurrency(string invoiceCurrency, string? invoiceRate, string orderCurrency, string orderRate, string accounting, string expected)
    {
        var order = _harness.AddOrder(Guid.NewGuid(), "PO-FX", "2026-12-01");
        ProcurementHarness.SetProperty(order, nameof(PurchaseOrder.Currency), orderCurrency);
        order.SetExchange(decimal.Parse(orderRate, CultureInfo.InvariantCulture), null, null);

        var factor = MatchEvidenceLoader.PriceFactor(
            invoiceCurrency,
            invoiceRate is null ? null : decimal.Parse(invoiceRate, CultureInfo.InvariantCulture),
            order,
            accounting);

        Assert.Equal(decimal.Parse(expected, CultureInfo.InvariantCulture), factor);
    }

    [Fact]
    public void PriceFactor_WithoutARateForAForeignInvoiceCurrencyIsUnknown()
    {
        var order = _harness.AddOrder(Guid.NewGuid(), "PO-FX", "2026-12-01");

        Assert.Null(MatchEvidenceLoader.PriceFactor("USD", null, order, "EUR"));
        Assert.Null(MatchEvidenceLoader.PriceFactor("USD", 0m, order, "EUR"));
    }

    [Fact]
    public void PriceFactor_RejectsAMissingOrder() =>
        Assert.Throws<ArgumentNullException>(() => MatchEvidenceLoader.PriceFactor("EUR", null, null!, "EUR"));

    [Fact]
    public async Task Load_RejectsMissingArguments()
    {
        var (supplier, order, _) = _data.AddOrder();
        var (invoice, _) = _data.AddInvoice(supplier);

        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Loader().LoadAsync(null!, [], order, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Loader().LoadAsync(invoice, null!, order, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => Loader().LoadAsync(invoice, [], null!, CancellationToken.None));
    }

    private MatchEvidenceLoader Loader() => _harness.Service<MatchEvidenceLoader>();
}
