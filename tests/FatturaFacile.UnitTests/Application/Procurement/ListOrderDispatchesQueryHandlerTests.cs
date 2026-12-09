// <copyright file="ListOrderDispatchesQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;
using MediatR;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ListOrderDispatchesQueryHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_ListsTheDispatchesOfTheOrderLatestFirst()
    {
        var order = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);
        var oldest = _harness.AddDispatch(order, "pdf", "2026-11-28");
        var latest = _harness.AddDispatch(order, "email", "2026-12-01");
        var middle = _harness.AddDispatch(order, "edi", "2026-11-30");

        var rows = await _harness.Send(new ListOrderDispatchesQuery(order.Id));

        Assert.Equal(new[] { latest.Id, middle.Id, oldest.Id }, rows.Select(r => r.Id));
        Assert.Equal(new[] { "email", "edi", "pdf" }, rows.Select(r => r.Channel));
    }

    [Fact]
    public async Task Handle_ListsTheDispatchesOfTheSameMomentByIdentifierDescending()
    {
        var order = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);
        var first = _harness.AddDispatch(order, "pdf");
        var second = _harness.AddDispatch(order, "email");

        var rows = await _harness.Send(new ListOrderDispatchesQuery(order.Id));

        Assert.Equal(new[] { first.Id, second.Id }.OrderDescending(), rows.Select(r => r.Id));
    }

    [Fact]
    public async Task Handle_MapsTheRecipientAndTheMetadataOfADispatch()
    {
        var order = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);
        var dispatch = _harness.AddDispatch(order);
        dispatch.Describe("buyer@acme.test", _harness.ActingUser, /*lang=json,strict*/ "{\"po_status\":\"sent\"}");

        var row = Assert.Single(await _harness.Send(new ListOrderDispatchesQuery(order.Id)));

        Assert.Equal(("buyer@acme.test", _harness.ActingUser), (row.Recipient, row.DispatchedBy));
        Assert.Equal("sent", row.Metadata!.Value.GetProperty("po_status").GetString());
    }

    [Fact]
    public async Task Handle_IgnoresTheDispatchesOfOtherOrders()
    {
        var order = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);
        var other = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);
        _ = _harness.AddDispatch(other);

        var rows = await _harness.Send(new ListOrderDispatchesQuery(order.Id));

        Assert.Empty(rows);
    }

    [Fact]
    public async Task Handle_FailsForAnUnknownOrder()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new ListOrderDispatchesQuery(Guid.NewGuid())));

        Assert.Equal("purchase_order_not_found", error.Code);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest()
    {
        var handler = _harness.Service<IRequestHandler<ListOrderDispatchesQuery, IReadOnlyList<PurchaseOrderDispatchDto>>>();

        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }
}
