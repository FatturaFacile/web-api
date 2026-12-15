// <copyright file="PurchaseOrderResolverTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.InvoiceMatching;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class PurchaseOrderResolverTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();
    private readonly InvoiceMatchFixtures _data;

    public PurchaseOrderResolverTests()
    {
        _data = new InvoiceMatchFixtures(_harness);
    }

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Resolve_AnExplicitOrderOfTheSupplierWins()
    {
        var (supplier, order, _) = _data.AddOrder();
        var (invoice, line) = _data.AddInvoice(supplier);

        var resolved = await ResolveAsync(invoice, [line], order.Id);

        Assert.Equal((order.Id, "explicit"), (resolved.Order!.Id, resolved.Source));
        Assert.Equal(order.PoNumber ?? order.OrderNumber, resolved.Value);
    }

    [Fact]
    public async Task Resolve_AnExplicitOrderOfAnotherSupplierOrUnknownIsNotFound()
    {
        var (_, foreignOrder, _) = _data.AddOrder();
        var (supplier, _, _) = _data.AddOrder();
        var (invoice, line) = _data.AddInvoice(supplier);

        var foreign = await ResolveAsync(invoice, [line], foreignOrder.Id);
        var unknown = await ResolveAsync(invoice, [line], Guid.NewGuid());

        Assert.Null(foreign.Order);
        Assert.Equal(PurchaseOrderResolution.NoSource, foreign.Source);
        Assert.Null(unknown.Order);
    }

    [Fact]
    public async Task Resolve_AnOrderAlreadyLinkedToTheInvoiceIsReused()
    {
        var (supplier, order, _) = _data.AddOrder();
        var (invoice, line) = _data.AddInvoice(supplier);
        invoice.LinkPurchaseOrder(order.Id);

        var resolved = await ResolveAsync(invoice, [line], null);

        Assert.Equal((order.Id, "linked"), (resolved.Order!.Id, resolved.Source));
    }

    [Fact]
    public async Task Resolve_ALinkToAnotherSuppliersOrderIsIgnored()
    {
        var (_, foreignOrder, _) = _data.AddOrder();
        var (supplier, _, _) = _data.AddOrder();
        var (invoice, line) = _data.AddInvoice(supplier);
        invoice.LinkPurchaseOrder(foreignOrder.Id);

        var resolved = await ResolveAsync(invoice, [line], null);

        Assert.NotEqual(foreignOrder.Id, resolved.Order?.Id);
        Assert.Equal(supplier, resolved.Order?.SupplierId);
    }

    [Fact]
    public async Task Resolve_FindsTheOrderNamedInTheXmlOrderReference()
    {
        var (supplier, order, _) = _data.AddOrder();
        var (invoice, line) = _data.AddInvoice(supplier);
        invoice.SetSource(null, null, $"<FatturaElettronica><DatiOrdineAcquisto><IdDocumento>{order.OrderNumber}</IdDocumento></DatiOrdineAcquisto></FatturaElettronica>", null);

        var resolved = await ResolveAsync(invoice, [line], null);

        Assert.Equal((order.Id, "xml", order.OrderNumber), (resolved.Order!.Id, resolved.Source, resolved.Value));
    }

    [Fact]
    public async Task Resolve_FindsTheOrderNumberInsideTheTextOfTheDocument()
    {
        var (supplier, order, _) = _data.AddOrder();
        var (invoice, line) = _data.AddInvoice(supplier);
        invoice.SetSource(null, null, null, $"Invoice for order {order.OrderNumber} thanks");

        var resolved = await ResolveAsync(invoice, [line], null);

        Assert.Equal((order.Id, "ocr"), (resolved.Order!.Id, resolved.Source));
    }

    [Fact]
    public async Task Resolve_FallsBackToTheOrderWhoseLinesTheInvoiceRecognises()
    {
        var (supplier, order, orderLine) = _data.AddOrder(10m, 5m);
        ProcurementHarness.SetProperty(orderLine, nameof(PurchaseOrderLine.Description), "Hex bolt");
        var (invoice, line) = _data.AddInvoice(supplier, 10m, 5m);
        ProcurementHarness.SetProperty(line, nameof(PassiveInvoiceLine.Description), "Hex bolt");

        var resolved = await ResolveAsync(invoice, [line], null);

        Assert.Equal((order.Id, "fallback"), (resolved.Order!.Id, resolved.Source));
    }

    [Fact]
    public async Task Resolve_ALineThatIsNotRecognisedLeavesTheInvoiceWithoutAnOrder()
    {
        var (supplier, _, orderLine) = _data.AddOrder(10m, 5m);
        ProcurementHarness.SetProperty(orderLine, nameof(PurchaseOrderLine.Description), "Hex bolt");
        var (invoice, line) = _data.AddInvoice(supplier, 10m, 9m);
        ProcurementHarness.SetProperty(line, nameof(PassiveInvoiceLine.Description), "Something else");

        var resolved = await ResolveAsync(invoice, [line], null);

        Assert.Null(resolved.Order);
    }

    [Fact]
    public async Task Resolve_TwoEquallyGoodOrdersAreAmbiguousAndGiveNoOrder()
    {
        var (supplier, _, firstLine) = _data.AddOrder(10m, 5m);
        ProcurementHarness.SetProperty(firstLine, nameof(PurchaseOrderLine.Description), "Hex bolt");
        var second = _harness.AddOrder(supplier, "PO-OTHER", "2026-12-02", status: PurchaseOrderStatus.Sent);
        var secondLine = _harness.AddOrderLine(second, 10m, 5m);
        ProcurementHarness.SetProperty(secondLine, nameof(PurchaseOrderLine.Description), "Hex bolt");
        var (invoice, line) = _data.AddInvoice(supplier, 10m, 5m);
        ProcurementHarness.SetProperty(line, nameof(PassiveInvoiceLine.Description), "Hex bolt");

        var resolved = await ResolveAsync(invoice, [line], null);

        Assert.Null(resolved.Order);
    }

    [Fact]
    public async Task Resolve_WithoutLinesTheHeaderNetAmountPicksTheOnlyOrderOfThatAmount()
    {
        var (supplier, order, _) = _data.AddOrder(10m, 5m);
        var (invoice, _) = _data.AddInvoice(supplier, 10m, 5m);

        var resolved = await ResolveAsync(invoice, [], null);
        var (other, _, _) = _data.AddOrder(1m, 1m);
        var (mismatch, _) = _data.AddInvoice(other, 7m, 7m);
        var none = await ResolveAsync(mismatch, [], null);

        Assert.Equal((order.Id, "fallback"), (resolved.Order!.Id, resolved.Source));
        Assert.Null(none.Order);
    }

    [Fact]
    public async Task Resolve_AnInvoiceWithoutAnyNetAmountMatchesNothingByHeader()
    {
        var (supplier, _, _) = _data.AddOrder();
        var (invoice, _) = _data.AddInvoice(supplier, 0m, 0m);

        var resolved = await ResolveAsync(invoice, [], null);

        Assert.Null(resolved.Order);
    }

    [Fact]
    public async Task Resolve_RejectsMissingArguments()
    {
        var resolver = _harness.Service<PurchaseOrderResolver>();
        var (supplier, _, _) = _data.AddOrder();
        var (invoice, _) = _data.AddInvoice(supplier);

        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => resolver.ResolveAsync(null!, [], null, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => resolver.ResolveAsync(invoice, null!, null, CancellationToken.None));
    }

    private Task<PurchaseOrderResolution> ResolveAsync(PassiveInvoice invoice, IReadOnlyList<PassiveInvoiceLine> lines, Guid? orderId) =>
        _harness.Service<PurchaseOrderResolver>().ResolveAsync(invoice, lines, orderId, CancellationToken.None);
}
