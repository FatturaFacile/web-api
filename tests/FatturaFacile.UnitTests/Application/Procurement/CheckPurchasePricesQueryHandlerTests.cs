// <copyright file="CheckPurchasePricesQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.PriceChecks;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class CheckPurchasePricesQueryHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();
    private readonly Supplier _supplier;
    private readonly PurchaseOrder _order;
    private readonly SupplierCatalog _bolt;

    public CheckPurchasePricesQueryHandlerTests()
    {
        _supplier = _harness.AddSupplier("A", "Alpha");
        _order = _harness.AddCommittedOrder(_supplier.Id, "PO-1", "2026-12-01", 100m);
        _bolt = _harness.AddCatalog(_supplier.Id, "PN-1", "Bolt");
        _ = _harness.AddPrice(_bolt.Id, 5m, "2026-12-10");
        _ = _harness.AddPricedLine(_order, 10m, 5m, 5m, _bolt.Id);
    }

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_ChecksTheLinesOfTheRequestAgainstTheOrder()
    {
        var input = new PriceCheckInput
        {
            PurchaseOrderId = _order.Id,
            TolerancePercent = 1m,
            Lines = [new PriceCheckLineInput { Code = "PN-1", UnitPrice = 5m }],
        };

        var result = await _harness.Send(new CheckPurchasePricesQuery(input));

        Assert.Equal(_order.Id, result.PurchaseOrderId);
        Assert.Equal("1.00", result.TolerancePercent);
        Assert.Equal(PriceCheckStatuses.Ok, Assert.Single(result.Lines).Status);
        Assert.Null(result.Lines[0].ListUnitPrice);
    }

    [Fact]
    public async Task Handle_TheDayOfTheRequestSelectsTheListPrice()
    {
        var input = new PriceCheckInput
        {
            PurchaseOrderId = _order.Id,
            Date = new DateOnly(2026, 12, 10),
            Lines = [new PriceCheckLineInput { Code = "PN-1", UnitPrice = 5m }],
        };

        var result = await _harness.Send(new CheckPurchasePricesQuery(input));

        Assert.Equal("5.0000", Assert.Single(result.Lines).ListUnitPrice);
    }

    [Fact]
    public async Task Handle_ReadsTheLinesOfTheInvoiceXmlAndUsesTheInvoiceDay()
    {
        var xml = FatturaPaXml.Document(lines: FatturaPaXml.Line(1, "Bolt", 10m, 6m, 60m, 22m, "<CodiceArticolo><CodiceTipo>X</CodiceTipo><CodiceValore>PN-1</CodiceValore></CodiceArticolo>"));
        var invoice = _harness.AddInvoiceDocument(_supplier.Id, "INV-1", "2026-12-15", 60m, xml);

        var result = await _harness.Send(new CheckPurchasePricesQuery(new PriceCheckInput { PurchaseOrderId = _order.Id, PassiveInvoiceId = invoice.Id }));

        var line = Assert.Single(result.Lines);
        Assert.Equal((PriceCheckStatuses.AboveOrder, "5.0000", "6.0000"), (line.Status, line.ListUnitPrice, line.InvoicedUnitPrice));
        Assert.True(result.HasDifferences);
    }

    [Fact]
    public async Task Handle_AnUnknownOrderIsAValidationError()
    {
        var exception = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new CheckPurchasePricesQuery(new PriceCheckInput { PurchaseOrderId = Guid.NewGuid(), Lines = [] })));

        Assert.Equal("The selected purchase order id is invalid.", Assert.Single(exception.Errors["purchase_order_id"]));
    }

    [Fact]
    public async Task Handle_AnUnknownInvoiceIsAValidationError()
    {
        var exception = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new CheckPurchasePricesQuery(new PriceCheckInput { PurchaseOrderId = _order.Id, PassiveInvoiceId = Guid.NewGuid() })));

        Assert.Equal("The selected passive invoice id is invalid.", Assert.Single(exception.Errors["passive_invoice_id"]));
    }

    [Fact]
    public async Task Handle_AnInvoiceWithoutXmlAndWithoutLinesCannotBeChecked()
    {
        var invoice = _harness.AddInvoiceDocument(_supplier.Id);

        var exception = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new CheckPurchasePricesQuery(new PriceCheckInput { PurchaseOrderId = _order.Id, PassiveInvoiceId = invoice.Id })));

        Assert.Contains("procurement", exception.Errors.Keys);
    }

    [Fact]
    public Task Handle_RejectsAMissingRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Handler<CheckPurchasePricesQuery, PriceCheckDto>().Handle(null!, CancellationToken.None));
}
