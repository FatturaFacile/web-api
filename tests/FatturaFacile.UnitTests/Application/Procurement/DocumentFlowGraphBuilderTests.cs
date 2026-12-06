// <copyright file="DocumentFlowGraphBuilderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.DocumentFlow;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class DocumentFlowGraphBuilderTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Build_LinksTheWholeChainAndMarksTheAnchor()
    {
        var flow = _harness.AddFlow();

        var graph = await BuildAsync(DocumentFlowTypes.PurchaseOrder, flow.Order.Id);

        Assert.Equal(
            [
                "requisition:" + flow.Requisition.Id,
                "rfq:" + flow.Rfq.Id,
                "framework_agreement:" + flow.Contract.Id,
                "purchase_order:" + flow.Order.Id,
                "goods_receipt:" + flow.Receipt.Id,
                "supplier_invoice:" + flow.CreditNote.Id,
                "supplier_invoice:" + flow.Invoice.Id,
                "purchase_return:" + flow.Return.Id,
            ],
            graph.Nodes.Select(n => n.Key));
        Assert.Equal(
            ["sourced_by", "awarded_to", "called_off_by", "received_by", "matched_by", "returned_by", "credited_by"],
            graph.Edges.Select(e => e.Relation));
        Assert.Equal(flow.Order.Id, Assert.Single(graph.Nodes, n => n.IsAnchor).Id);
        Assert.Equal([flow.Order], graph.Orders);
    }

    [Fact]
    public async Task Build_CopiesTheFiguresOfEachDocument()
    {
        var flow = _harness.AddFlow();

        var graph = await BuildAsync(DocumentFlowTypes.Rfq, flow.Rfq.Id);

        var requisition = graph.Nodes.Single(n => string.Equals(n.Type, DocumentFlowTypes.Requisition, StringComparison.Ordinal));
        Assert.Equal(("250.00", "EUR", "2026-12-01", flow.Requisition.RequisitionNumber), (requisition.Amount, requisition.Currency, requisition.Date, requisition.Number));
        var order = graph.Nodes.Single(n => string.Equals(n.Type, DocumentFlowTypes.PurchaseOrder, StringComparison.Ordinal));
        Assert.Equal(("PO-1", "approved", "100.00", (Guid?)flow.Supplier.Id), (order.Number, order.Status, order.Amount, order.SupplierId));
        var invoice = graph.Nodes.Single(n => string.Equals(n.Key, "supplier_invoice:" + flow.Invoice.Id, StringComparison.Ordinal));
        Assert.Equal(((Guid?)flow.Run.Id, InvoiceMatchStatuses.Matched), (invoice.RunId, invoice.Status));
        var credit = graph.Nodes.Single(n => string.Equals(n.Key, "supplier_invoice:" + flow.CreditNote.Id, StringComparison.Ordinal));
        Assert.Null(credit.RunId);
        Assert.Null(credit.Status);
        var receipt = graph.Nodes.Single(n => string.Equals(n.Type, DocumentFlowTypes.GoodsReceipt, StringComparison.Ordinal));
        Assert.Equal(PurchaseReceipt.PassedInspection, receipt.Status);
        Assert.Null(receipt.Amount);
        Assert.DoesNotContain(graph.Nodes, n => n.IsAnchor && !string.Equals(n.Type, DocumentFlowTypes.Rfq, StringComparison.Ordinal));
    }

    [Fact]
    public async Task Build_AnInvoiceWithoutARunIsInvoicedByTheOrderWithItsOwnMatchStatus()
    {
        var flow = _harness.AddFlow();
        var extra = _harness.AddInvoiceDocument(flow.Supplier.Id, "INV-2", "2026-12-06", 10m, orderId: flow.Order.Id);
        extra.RecordMatchStatus("unmatched");

        var graph = await BuildAsync(DocumentFlowTypes.PurchaseOrder, flow.Order.Id);

        var edge = Assert.Single(graph.Edges, e => string.Equals(e.To, "supplier_invoice:" + extra.Id, StringComparison.Ordinal));
        Assert.Equal("invoiced_by", edge.Relation);
        Assert.Equal("unmatched", graph.Nodes.Single(n => n.Id == extra.Id).Status);
    }

    [Fact]
    public async Task Build_AReturnOfAReceiptHangsOffTheReceipt()
    {
        var flow = _harness.AddFlow();
        ProcurementHarness.SetProperty(flow.Return, nameof(PurchaseReturn.PurchaseReceiptId), flow.Receipt.Id);

        var graph = await BuildAsync(DocumentFlowTypes.PurchaseOrder, flow.Order.Id);

        var edge = Assert.Single(graph.Edges, e => string.Equals(e.Relation, "returned_by", StringComparison.Ordinal));
        Assert.Equal("goods_receipt:" + flow.Receipt.Id, edge.From);
    }

    [Fact]
    public async Task Build_AnOrderOfARequisitionWithoutARfqIsConvertedFromIt()
    {
        var supplier = _harness.AddSupplier();
        var requisition = _harness.AddRequisition();
        var order = _harness.AddCommittedOrder(supplier.Id, "PO-3", "2026-12-02", 10m);
        order.LinkSources(null, requisition.Id);

        var graph = await BuildAsync(DocumentFlowTypes.Requisition, requisition.Id);

        var edge = Assert.Single(graph.Edges);
        Assert.Equal(("converted_to", "requisition:" + requisition.Id, "purchase_order:" + order.Id), (edge.Relation, edge.From, edge.To));
    }

    [Fact]
    public async Task Build_RejectsAMissingScope() =>
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Service<DocumentFlowGraphBuilder>().BuildAsync(DocumentFlowTypes.Rfq, Guid.NewGuid(), null!, CancellationToken.None));

    [Fact]
    public async Task Build_RejectsAMissingType() =>
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Service<DocumentFlowGraphBuilder>().BuildAsync(null!, Guid.NewGuid(), new DocumentFlowScope([], [], [], []), CancellationToken.None));

    private async Task<DocumentFlowGraph> BuildAsync(string type, Guid id)
    {
        var scope = await _harness.Service<DocumentFlowResolver>().ResolveAsync(type, id, CancellationToken.None);
        return await _harness.Service<DocumentFlowGraphBuilder>().BuildAsync(type, id, scope, CancellationToken.None);
    }
}
