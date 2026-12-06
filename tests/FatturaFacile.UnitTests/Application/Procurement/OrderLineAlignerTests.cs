// <copyright file="OrderLineAlignerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.InvoiceMatching;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class OrderLineAlignerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();
    private readonly PurchaseOrder _order;

    public OrderLineAlignerTests()
    {
        var supplier = _harness.AddSupplier();
        _order = _harness.AddOrder(supplier.Id, "PO-1", "2026-12-01");
    }

    public void Dispose() => _harness.Dispose();

    [Fact]
    public void Align_AQuotedPartNumberOrSkuIsAnExactMatch()
    {
        var bolt = OrderLine("Bolt", 5m, partNumber: "PN-100");
        var nut = OrderLine("Nut", 5m, sku: "SKU 200");
        var first = InvoiceLine("Item pn100 delivered", 9m);
        var second = InvoiceLine("Ref sku-200", 9m);

        var aligned = OrderLineAligner.Align([first, second], [bolt, nut]);

        Assert.Equal(bolt, aligned[first.Id]);
        Assert.Equal(nut, aligned[second.Id]);
    }

    [Fact]
    public void Align_AnIdenticalDescriptionIgnoringCaseAndSpacesIsAnExactMatch()
    {
        var bolt = OrderLine("Hex   bolt", 5m);
        var washer = OrderLine("Washer", 5m);
        var line = InvoiceLine("  HEX bolt ", 99m);

        var aligned = OrderLineAligner.Align([line], [washer, bolt]);

        Assert.Equal(bolt, aligned[line.Id]);
    }

    [Fact]
    public void Align_ASimilarDescriptionIsMatchedToTheClosestOrderLine()
    {
        var plain = OrderLine("hex bolt zinc plated m8", 5m);
        var other = OrderLine("completely different thing", 5m);
        var line = InvoiceLine("hex bolt zinc plated m10", 5m);

        var aligned = OrderLineAligner.Align([line], [other, plain]);

        Assert.Equal(plain, aligned[line.Id]);
    }

    [Fact]
    public void Align_AmongEquallySimilarDescriptionsTheClosestPriceWins()
    {
        var far = OrderLine("hex bolt xx1", 9m);
        var near = OrderLine("hex bolt xx2", 5.1m);
        var line = InvoiceLine("hex bolt xx3", 5m);

        var aligned = OrderLineAligner.Align([line], [far, near]);

        Assert.Equal(near, aligned[line.Id]);
    }

    [Fact]
    public void Align_ALineWithoutAnySimilarityFallsBackToTheOnlyOrderLineAtThatPrice()
    {
        var cheap = OrderLine("Alpha", 3m);
        var dear = OrderLine("Beta", 7m);
        var line = InvoiceLine("Zzzzzz qqqq", 7m);

        var aligned = OrderLineAligner.Align([line], [cheap, dear]);

        Assert.Equal(dear, aligned[line.Id]);
    }

    [Fact]
    public void Align_APriceSharedByTwoOrderLinesIsNotUnique()
    {
        var first = OrderLine("Alpha", 7m);
        var second = OrderLine("Beta", 7m);
        var line = InvoiceLine("Zzzzzz qqqq", 7m);

        var aligned = OrderLineAligner.Align([line], [first, second]);

        Assert.Empty(aligned);
    }

    [Fact]
    public void Align_ABlankDescriptionCanStillMatchByPrice()
    {
        var only = OrderLine("Alpha", 4m);
        var line = InvoiceLine(" ", 4m);

        var aligned = OrderLineAligner.Align([line], [only]);

        Assert.Equal(only, aligned[line.Id]);
    }

    [Fact]
    public void Align_NothingToMatchGivesAnEmptyMap()
    {
        Assert.Empty(OrderLineAligner.Align([], [OrderLine("Alpha", 1m)]));
        Assert.Empty(OrderLineAligner.Align([InvoiceLine("Alpha", 1m)], []));
    }

    [Fact]
    public void Align_RejectsMissingArguments()
    {
        Assert.Throws<ArgumentNullException>(() => OrderLineAligner.Align(null!, []));
        Assert.Throws<ArgumentNullException>(() => OrderLineAligner.Align([], null!));
    }

    private static PassiveInvoiceLine InvoiceLine(string description, decimal unitPrice)
    {
        var line = new PassiveInvoiceLine(Guid.NewGuid(), 1, description, unitPrice, unitPrice, 22m);
        line.SetDetails(1m, "pz", null);
        return line;
    }

    private MatchOrderLine OrderLine(string description, decimal unitPrice, string? partNumber = null, string? sku = null)
    {
        var line = _harness.AddOrderLine(_order, 1m, unitPrice);
        ProcurementHarness.SetProperty(line, nameof(PurchaseOrderLine.Description), description);
        return new MatchOrderLine(line, partNumber, sku, null);
    }
}
