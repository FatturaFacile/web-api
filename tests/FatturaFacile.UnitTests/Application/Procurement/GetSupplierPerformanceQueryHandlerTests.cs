// <copyright file="GetSupplierPerformanceQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Performance;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class GetSupplierPerformanceQueryHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_ComputesTheFiguresOfThePeriodOfTheRequest()
    {
        var supplier = _harness.AddSupplier();
        var order = _harness.AddOrder(supplier.Id, "PO-1", "2026-01-01", due: "2026-02-01");
        _ = _harness.AddReceipt(supplier.Id, order.Id, "2026-01-20", 10m);
        _ = _harness.AddReceipt(supplier.Id, order.Id, "2025-06-01", 10m);
        var period = new ProcurementPeriodInput { From = new Optional<string?>("2026-01-01"), To = new Optional<string?>("2026-12-31") };

        var dto = await _harness.Send(new GetSupplierPerformanceQuery(supplier.Id, period));

        Assert.Equal(1, dto.ReceiptLines);
        Assert.Equal("100.00", dto.OnTimeDeliveryRate);
        Assert.Equal("A", dto.OverallRating);
    }

    [Fact]
    public async Task Handle_DefaultsTheWindowFromTheStartOfTheYearToToday()
    {
        var supplier = _harness.AddSupplier();
        _ = _harness.AddReceipt(supplier.Id, orderId: null, "2026-12-01", 1m);
        _ = _harness.AddReceipt(supplier.Id, orderId: null, "2026-12-02", 1m);
        _ = _harness.AddReceipt(supplier.Id, orderId: null, "2025-12-31", 1m);

        var dto = await _harness.Send(new GetSupplierPerformanceQuery(supplier.Id, new ProcurementPeriodInput()));

        Assert.Equal(1, dto.ReceiptLines);
    }

    [Fact]
    public Task Handle_FailsForAnUnknownSupplier() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new GetSupplierPerformanceQuery(Guid.NewGuid(), new ProcurementPeriodInput())));

    [Fact]
    public async Task Handle_RejectsAMissingRequest()
    {
        var handler = _harness.Handler<GetSupplierPerformanceQuery, SupplierPerformanceDto>();

        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }
}
