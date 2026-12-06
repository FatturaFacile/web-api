// <copyright file="DocumentFlowResolverTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.DocumentFlow;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class DocumentFlowResolverTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Theory]
    [InlineData(DocumentFlowTypes.Requisition)]
    [InlineData(DocumentFlowTypes.Rfq)]
    [InlineData(DocumentFlowTypes.PurchaseOrder)]
    [InlineData(DocumentFlowTypes.GoodsReceipt)]
    [InlineData(DocumentFlowTypes.PurchaseReturn)]
    [InlineData(DocumentFlowTypes.SupplierInvoice)]
    public async Task Resolve_EveryEntryTypeReachesTheWholeChain(string type)
    {
        var flow = _harness.AddFlow();
        var id = type switch
        {
            DocumentFlowTypes.Requisition => flow.Requisition.Id,
            DocumentFlowTypes.Rfq => flow.Rfq.Id,
            DocumentFlowTypes.PurchaseOrder => flow.Order.Id,
            DocumentFlowTypes.GoodsReceipt => flow.Receipt.Id,
            DocumentFlowTypes.PurchaseReturn => flow.Return.Id,
            _ => flow.Invoice.Id,
        };

        var scope = await _harness.Service<DocumentFlowResolver>().ResolveAsync(type, id, CancellationToken.None);

        Assert.Equal([flow.Requisition.Id], scope.Requisitions);
        Assert.Equal([flow.Rfq.Id], scope.Rfqs);
        Assert.Equal([flow.Order.Id], scope.Orders);
        Assert.Equal([flow.Invoice.Id], scope.Invoices);
    }

    [Fact]
    public async Task Resolve_ACreditNoteLeadsBackToTheOrderOfItsReturn()
    {
        var flow = _harness.AddFlow();

        var scope = await _harness.Service<DocumentFlowResolver>().ResolveAsync(DocumentFlowTypes.SupplierInvoice, flow.CreditNote.Id, CancellationToken.None);

        Assert.Equal([flow.Order.Id], scope.Orders);
        Assert.Contains(flow.CreditNote.Id, scope.Invoices);
        Assert.Contains(flow.Invoice.Id, scope.Invoices);
    }

    [Fact]
    public async Task Resolve_AnInvoiceSettlingAnotherOrderPullsThatOrderIn()
    {
        var flow = _harness.AddFlow();
        var other = _harness.AddCommittedOrder(flow.Supplier.Id, "PO-2", "2026-12-02", 10m);
        _ = _harness.AddMatchRun(flow.Invoice, other, current: false);

        var scope = await _harness.Service<DocumentFlowResolver>().ResolveAsync(DocumentFlowTypes.PurchaseOrder, flow.Order.Id, CancellationToken.None);

        Assert.Equal([flow.Order.Id, other.Id], scope.Orders);
    }

    [Fact]
    public async Task Resolve_AStandaloneOrderHasNoUpstreamDocuments()
    {
        var supplier = _harness.AddSupplier();
        var order = _harness.AddCommittedOrder(supplier.Id, "PO-9", "2026-12-02", 10m);

        var scope = await _harness.Service<DocumentFlowResolver>().ResolveAsync(DocumentFlowTypes.PurchaseOrder, order.Id, CancellationToken.None);

        Assert.Empty(scope.Requisitions);
        Assert.Empty(scope.Rfqs);
        Assert.Equal([order.Id], scope.Orders);
        Assert.Empty(scope.Invoices);
    }

    [Theory]
    [InlineData(DocumentFlowTypes.Requisition)]
    [InlineData(DocumentFlowTypes.Rfq)]
    [InlineData(DocumentFlowTypes.PurchaseOrder)]
    [InlineData(DocumentFlowTypes.GoodsReceipt)]
    [InlineData(DocumentFlowTypes.PurchaseReturn)]
    [InlineData(DocumentFlowTypes.SupplierInvoice)]
    public async Task Resolve_AnUnknownDocumentIsNotFound(string type)
    {
        _ = _harness.AddFlow();

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Service<DocumentFlowResolver>().ResolveAsync(type, Guid.NewGuid(), CancellationToken.None));
    }

    [Fact]
    public async Task Resolve_AnInvoiceWithoutAnyOrderIsNotFound()
    {
        var supplier = _harness.AddSupplier();
        var invoice = _harness.AddInvoiceDocument(supplier.Id);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Service<DocumentFlowResolver>().ResolveAsync(DocumentFlowTypes.SupplierInvoice, invoice.Id, CancellationToken.None));
    }

    [Fact]
    public async Task Resolve_RejectsAMissingType() =>
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Service<DocumentFlowResolver>().ResolveAsync(null!, Guid.NewGuid(), CancellationToken.None));
}
