// <copyright file="DispatchProcurementOrderCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;
using MediatR;

#pragma warning disable IDE0042 // The recorded event is read member by member.

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class DispatchProcurementOrderCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_TheFirstDispatchOfAnApprovedOrderMovesItToSent()
    {
        var order = _harness.AddFulfilmentOrder();
        var user = _harness.ActingUser;

        var dto = await _harness.Send(new DispatchProcurementOrderCommand(order.Id, new DispatchOrderInput { Channel = "email", Recipient = "  buyer@acme.test " }));

        Assert.Equal(PurchaseOrderStatus.Sent, order.Status);
        Assert.Equal(_harness.Now, order.SentAt);
        Assert.Equal("email", order.DispatchChannel);
        Assert.Equal((order.Id, "email", "sent", "buyer@acme.test", user, _harness.Now), (dto.PurchaseOrderId, dto.Channel, dto.Status, dto.Recipient, dto.DispatchedBy, dto.DispatchedAt));
        Assert.StartsWith("EMAIL-PO-1-", dto.MessageReference, StringComparison.Ordinal);
        Assert.Equal(PurchaseOrderReferences.DispatchTokenLength, dto.MessageReference.Length - "EMAIL-PO-1-".Length);
        Assert.Equal("sent", dto.Metadata!.Value.GetProperty("po_status").GetString());
        Assert.Single(_harness.Repository<PurchaseOrderDispatch>().Added);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_APdfNeedsNoRecipient()
    {
        var order = _harness.AddFulfilmentOrder();

        var dto = await _harness.Send(new DispatchProcurementOrderCommand(order.Id, new DispatchOrderInput { Channel = "pdf" }));

        Assert.Equal(("pdf", null), (dto.Channel, dto.Recipient));
        Assert.StartsWith("PDF-PO-1-", dto.MessageReference, StringComparison.Ordinal);
        Assert.Equal(PurchaseOrderStatus.Sent, order.Status);
    }

    [Fact]
    public async Task Handle_ABlankRecipientOfAPdfIsStoredAsNothing()
    {
        var order = _harness.AddFulfilmentOrder();

        var dto = await _harness.Send(new DispatchProcurementOrderCommand(order.Id, new DispatchOrderInput { Channel = "pdf", Recipient = "   " }));

        Assert.Null(dto.Recipient);
    }

    [Theory]
    [InlineData(PurchaseOrderStatus.Sent)]
    [InlineData(PurchaseOrderStatus.Confirmed)]
    [InlineData(PurchaseOrderStatus.PartiallyReceived)]
    public async Task Handle_ARepeatedDispatchKeepsTheStatus(string status)
    {
        var order = _harness.AddFulfilmentOrder(status);
        var earlier = _harness.Now.AddDays(-3);
        ProcurementHarness.SetProperty(order, nameof(PurchaseOrder.SentAt), earlier);

        var dto = await _harness.Send(new DispatchProcurementOrderCommand(order.Id, new DispatchOrderInput { Channel = "edi", Recipient = "EDI-1" }));

        Assert.Equal(status, order.Status);
        Assert.Equal(earlier, order.SentAt);
        Assert.Equal("edi", order.DispatchChannel);
        Assert.Equal(status, dto.Metadata!.Value.GetProperty("po_status").GetString());
    }

    [Fact]
    public async Task Handle_JournalsTheStatusBeforeTheChannelAndTheReference()
    {
        var order = _harness.AddFulfilmentOrder();

        var dto = await _harness.Send(new DispatchProcurementOrderCommand(order.Id, new DispatchOrderInput { Channel = "peppol", Recipient = "0088:123" }));

        var recorded = Assert.Single(_harness.Events);
        Assert.Equal((order.Id, "dispatched"), (recorded.DocumentId, recorded.Name));
        Assert.Equal(PurchaseOrderStatus.Approved, recorded.Payload!["status"]);
        Assert.Equal("peppol", recorded.Payload["channel"]);
        Assert.Equal(dto.MessageReference, recorded.Payload["reference"]);
    }

    [Fact]
    public async Task Handle_UsesThePurchaseOrderNumberForTheReferenceWhenThereIsOne()
    {
        var order = _harness.AddFulfilmentOrder();
        ProcurementHarness.SetProperty(order, nameof(PurchaseOrder.PoNumber), "PO-LEGACY");

        var dto = await _harness.Send(new DispatchProcurementOrderCommand(order.Id, new DispatchOrderInput { Channel = "pdf" }));

        Assert.StartsWith("PDF-PO-LEGACY-", dto.MessageReference, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Handle_FallsBackToTheOrderNumberWithoutAPurchaseOrderNumber()
    {
        var order = _harness.AddFulfilmentOrder();
        ProcurementHarness.SetProperty(order, nameof(PurchaseOrder.PoNumber), null);

        var dto = await _harness.Send(new DispatchProcurementOrderCommand(order.Id, new DispatchOrderInput { Channel = "pdf" }));

        Assert.StartsWith("PDF-PO-1-", dto.MessageReference, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("email")]
    [InlineData("edi")]
    [InlineData("peppol")]
    public async Task Handle_RequiresARecipientForEveryChannelButPdf(string channel)
    {
        var order = _harness.AddFulfilmentOrder();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new DispatchProcurementOrderCommand(order.Id, new DispatchOrderInput { Channel = channel, Recipient = "  " })));

        Assert.Equal("recipient", Assert.Single(error.Errors.Keys));
        Assert.Equal(PurchaseOrderStatus.Approved, order.Status);
        Assert.Empty(_harness.Repository<PurchaseOrderDispatch>().Items);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData(PurchaseOrderStatus.Draft)]
    [InlineData(PurchaseOrderStatus.PendingApproval)]
    [InlineData(PurchaseOrderStatus.Received)]
    [InlineData(PurchaseOrderStatus.Closed)]
    [InlineData(PurchaseOrderStatus.Cancelled)]
    public async Task Handle_RefusesTheStatusesThatCannotBeDispatched(string status)
    {
        var order = _harness.AddFulfilmentOrder(status);

        var error = await Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.Send(new DispatchProcurementOrderCommand(order.Id, new DispatchOrderInput { Channel = "pdf" })));

        Assert.Equal("purchase_order_not_dispatchable", error.Code);
        Assert.Equal(status, order.Status);
        Assert.Empty(_harness.Events);
    }

    [Fact]
    public async Task Handle_FailsForAnUnknownOrder()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new DispatchProcurementOrderCommand(Guid.NewGuid(), new DispatchOrderInput { Channel = "pdf" })));

        Assert.Equal("purchase_order_not_found", error.Code);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest()
    {
        var handler = _harness.Service<IRequestHandler<DispatchProcurementOrderCommand, PurchaseOrderDispatchDto>>();

        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_TheMetadataIsAJsonObject()
    {
        var order = _harness.AddFulfilmentOrder();

        var dto = await _harness.Send(new DispatchProcurementOrderCommand(order.Id, new DispatchOrderInput { Channel = "pdf" }));

        Assert.Equal(JsonValueKind.Object, dto.Metadata!.Value.ValueKind);
    }
}
