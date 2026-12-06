// <copyright file="InvoiceLineStoreTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Invoices;

public sealed class InvoiceLineStoreTests
{
    private readonly InvoiceHarness _invoices = new();

    [Fact]
    public async Task List_ReturnsTheLinesOfTheInvoiceInOrder()
    {
        var invoice = _invoices.AddInvoice();
        var other = _invoices.AddInvoice("INV-2");
        _ = _invoices.AddInvoiceItem(invoice, "Second", 1);
        _ = _invoices.AddInvoiceItem(invoice, "First", 0);
        _ = _invoices.AddInvoiceItem(other, "Other", 0);

        var lines = await _invoices.Lines.ListAsync(invoice.Id, CancellationToken.None);

        Assert.Equal(["First", "Second"], lines.Select(l => l.Description));
    }

    [Fact]
    public async Task Write_StoresEveryDraftWithItsAttributesAndSetsTheTotals()
    {
        var invoice = _invoices.AddInvoice(gross: 0m, tax: 0m);
        var product = Guid.NewGuid();
        var orderLine = Guid.NewGuid();
        var noteLine = Guid.NewGuid();
        var deducted = Guid.NewGuid();
        var drafts = new List<InvoiceLineDraft>
        {
            new("Full", 2m, 50m, 22m, 10m)
            {
                ProductId = product,
                Uom = "KG",
                SalesOrderItemId = orderLine,
                DeliveryNoteItemId = noteLine,
                DeductedInvoiceItemId = deducted,
                TaricCode = "12345678",
                CountryOfOrigin = "CH",
                OriginType = InvoiceItem.OriginPreferential,
                MadeInLabel = "Swiss made",
                CompetenceStartDate = new DateOnly(2026, 1, 1),
                CompetenceEndDate = new DateOnly(2026, 2, 1),
            },
            new("Plain", 1m, 100m, 0m),
        };

        var totals = await _invoices.Lines.WriteAsync(invoice, drafts, CancellationToken.None);

        var stored = _invoices.InvoiceItems.Added;
        Assert.Equal([0, 1], stored.Select(i => i.Position));
        Assert.Equal((product, "KG", orderLine, noteLine, deducted), (stored[0].ProductId, stored[0].Uom, stored[0].SalesOrderItemId, stored[0].DeliveryNoteItemId, stored[0].DeductedInvoiceItemId));
        Assert.Equal(("12345678", "CH", InvoiceItem.OriginPreferential, "Swiss made"), (stored[0].TaricCode, stored[0].CountryOfOrigin, stored[0].OriginType, stored[0].MadeInLabel));
        Assert.Equal((new DateOnly(2026, 1, 1), new DateOnly(2026, 2, 1)), (stored[0].CompetenceStartDate, stored[0].CompetenceEndDate));
        Assert.Equal((10m, 90m), (stored[0].DiscountPercentage, stored[0].LineTotal));
        Assert.Equal(InvoiceItem.DefaultUom, stored[1].Uom);
        Assert.All(stored, i => Assert.Equal(invoice.TenantId, i.TenantId));
        Assert.Equal((totals.TotalNet, totals.TotalTax, totals.TotalGross), (invoice.TotalNet, invoice.TotalTax, invoice.TotalGross));
        Assert.Equal(190m, invoice.TotalNet);
    }

    [Fact]
    public async Task Write_AnInvoiceWithoutTenantTakesTheActiveTenant()
    {
        var invoice = new Invoice(Guid.NewGuid(), "INV-9", InvoiceTypes.Standard, SalesFixtures.Today, "EUR");

        _ = await _invoices.Lines.WriteAsync(invoice, [new InvoiceLineDraft("A", 1m, 1m, 0m)], CancellationToken.None);

        Assert.Equal(_invoices.Sales.TenantId, _invoices.InvoiceItems.Added.Single().TenantId);
    }

    [Fact]
    public async Task Write_NullArguments_Throw()
    {
        var invoice = _invoices.AddInvoice();

        await Assert.ThrowsAsync<ArgumentNullException>(() => _invoices.Lines.WriteAsync(null!, [], CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _invoices.Lines.WriteAsync(invoice, null!, CancellationToken.None));
    }
}
