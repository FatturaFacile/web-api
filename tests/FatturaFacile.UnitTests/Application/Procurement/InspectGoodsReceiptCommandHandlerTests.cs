// <copyright file="InspectGoodsReceiptCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class InspectGoodsReceiptCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_RecordsTheInspectionSavesOnceAndPresentsTheLines()
    {
        var order = _harness.AddFulfilmentOrder();
        var line = _harness.AddFulfilmentLine(order);
        var (receipt, rows) = _harness.AddInspectionReceipt(order, line, "RCV-INS", 6m, 4m);

        var dto = await Inspect(receipt.Id, (rows[0].Id, 6m), (rows[1].Id, 1m));

        Assert.Equal((receipt.Id, "conditional", true), (dto.Id, dto.InspectionStatus, dto.InspectionRequired));
        Assert.Equal(_harness.Now, dto.InspectedAt);
        Assert.Equal(2, dto.Lines!.Count);
        var first = dto.Lines.Single(l => l.Id == rows[0].Id);
        var second = dto.Lines.Single(l => l.Id == rows[1].Id);
        Assert.Equal(("passed", "6.0000"), (first.InspectionStatus, first.QuantityReleased));
        Assert.Equal(("partial", "1.0000"), (second.InspectionStatus, second.QuantityReleased));
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.AtLeastOnce);
    }

    [Fact]
    public async Task Handle_AnUnknownReceiptIsNotFound()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => Inspect(Guid.NewGuid(), (Guid.NewGuid(), 1m)));

        Assert.Equal("purchase_receipt_not_found", error.Code);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ARuleViolationSavesNothing()
    {
        var order = _harness.AddFulfilmentOrder();
        var line = _harness.AddFulfilmentLine(order);
        var (receipt, rows) = _harness.AddInspectionReceipt(order, line);

        _ = await Assert.ThrowsAsync<RequestValidationException>(() => Inspect(receipt.Id, (rows[0].Id, 99m)));

        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_RefusesAnUnauthenticatedCaller()
    {
        var order = _harness.AddFulfilmentOrder();
        var line = _harness.AddFulfilmentLine(order);
        var (receipt, rows) = _harness.AddInspectionReceipt(order, line);
        _harness.CurrentUser.SetupGet(u => u.UserId).Returns((Guid?)null);

        _ = await Assert.ThrowsAsync<UnauthenticatedException>(() => Inspect(receipt.Id, (rows[0].Id, 1m)));
    }

    [Fact]
    public async Task Handle_RefusesANullRequest() =>
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Handler<InspectGoodsReceiptCommand, PurchaseReceiptDto>().Handle(null!, CancellationToken.None));

    private Task<PurchaseReceiptDto> Inspect(Guid receipt, params (Guid Line, decimal Released)[] rows) =>
        _harness.Send(new InspectGoodsReceiptCommand(receipt, new InspectionInput { Results = [.. rows.Select(r => new InspectionResultInput { PurchaseReceiptLineId = r.Line, QuantityReleased = r.Released })] }));
}
