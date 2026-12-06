// <copyright file="GetDocumentFlowQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.DocumentFlow;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class GetDocumentFlowQueryHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_ReturnsTheNodesTheEdgesAndTheQuantitiesAroundTheAnchor()
    {
        var flow = _harness.AddFlow();

        var dto = await _harness.Send(new GetDocumentFlowQuery(DocumentFlowTypes.GoodsReceipt, flow.Receipt.Id));

        Assert.Equal(new DocumentFlowAnchorDto(DocumentFlowTypes.GoodsReceipt, flow.Receipt.Id), dto.Anchor);
        Assert.Equal(8, dto.Nodes.Count);
        Assert.Equal(7, dto.Edges.Count);
        Assert.Equal("6.0000", dto.Quantities.Received);
        Assert.Equal(flow.Order.Id, Assert.Single(dto.Orders).PurchaseOrderId);
        Assert.Equal(flow.Receipt.Id, Assert.Single(dto.Nodes, n => n.IsAnchor).Id);
    }

    [Fact]
    public Task Handle_AnUnknownDocumentIsNotFound() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new GetDocumentFlowQuery(DocumentFlowTypes.PurchaseOrder, Guid.NewGuid())));

    [Fact]
    public Task Handle_RejectsAMissingRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Handler<GetDocumentFlowQuery, DocumentFlowDto>().Handle(null!, CancellationToken.None));
}
