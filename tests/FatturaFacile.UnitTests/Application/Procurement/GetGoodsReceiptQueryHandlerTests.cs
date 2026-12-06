// <copyright file="GetGoodsReceiptQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class GetGoodsReceiptQueryHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_ReturnsTheReceiptWithItsLines()
    {
        var order = _harness.AddFulfilmentOrder();
        var line = _harness.AddFulfilmentLine(order);
        var receipt = _harness.AddPurchaseReceipt(order);
        var row = _harness.AddPurchaseReceiptLine(receipt, line, 10m, 8m, 2m);

        var dto = await _harness.Send(new GetGoodsReceiptQuery(receipt.Id));

        Assert.Equal((receipt.Id, order.Id, "RCV-1"), (dto.Id, dto.PurchaseOrderId, dto.ReceiptNumber));
        var shown = Assert.Single(dto.Lines!);
        Assert.Equal((row.Id, "10.0000", "8.0000", "2.0000"), (shown.Id, shown.QuantityReceived, shown.QuantityAccepted, shown.QuantityRejected));
    }

    [Fact]
    public async Task Handle_AnUnknownReceiptIsNotFound() =>
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new GetGoodsReceiptQuery(Guid.NewGuid())));

    [Fact]
    public async Task Handle_RefusesANullRequest() =>
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Handler<GetGoodsReceiptQuery, PurchaseReceiptDto>().Handle(null!, CancellationToken.None));
}
