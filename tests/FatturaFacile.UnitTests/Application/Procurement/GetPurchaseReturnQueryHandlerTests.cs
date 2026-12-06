// <copyright file="GetPurchaseReturnQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class GetPurchaseReturnQueryHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_ReturnsTheReturnWithItsLines()
    {
        var order = _harness.AddFulfilmentOrder();
        var line = _harness.AddFulfilmentLine(order);
        var purchaseReturn = _harness.AddPurchaseReturn(order, line);

        var dto = await _harness.Send(new GetPurchaseReturnQuery(purchaseReturn.Id));

        Assert.Equal((purchaseReturn.Id, order.Id, order.SupplierId, "credit_requested", 10m, "Damaged"), (dto.Id, dto.PurchaseOrderId, dto.SupplierId, dto.Status, dto.TotalAmount, dto.Reason));
        _ = Assert.Single(dto.Lines!);
    }

    [Fact]
    public async Task Handle_AnUnknownReturnIsNotFound() =>
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new GetPurchaseReturnQuery(Guid.NewGuid())));

    [Fact]
    public async Task Handle_RefusesANullRequest() =>
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Handler<GetPurchaseReturnQuery, PurchaseReturnDto>().Handle(null!, CancellationToken.None));
}
