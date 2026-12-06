// <copyright file="GetSupplierSrmScorecardQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Performance;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class GetSupplierSrmScorecardQueryHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_RatesTheSupplierOverThePeriodOfTheRequest()
    {
        var supplier = _harness.AddSupplier();
        var order = _harness.AddOrder(supplier.Id, "PO-1", "2026-01-01", due: "2026-02-01");
        _ = _harness.AddReceipt(supplier.Id, order.Id, "2026-01-20", 10m);
        var period = new ProcurementPeriodInput { From = new Optional<string?>("2026-01-01"), To = new Optional<string?>("2026-06-30") };

        var rating = await _harness.Send(new GetSupplierSrmScorecardQuery(supplier.Id, period));

        Assert.Equal(supplier.Id, rating.SupplierId);
        Assert.Equal(new SrmPeriodDto("2026-01-01", "2026-06-30"), rating.Period);
        Assert.Equal("100.00", rating.Score);
        Assert.Equal("A", rating.Tier);
        Assert.Equal(1, rating.Sample.ReceiptLines);
    }

    [Fact]
    public async Task Handle_DefaultsTheWindowFromTheStartOfTheYearToToday()
    {
        var supplier = _harness.AddSupplier();

        var rating = await _harness.Send(new GetSupplierSrmScorecardQuery(supplier.Id, new ProcurementPeriodInput()));

        Assert.Equal(new SrmPeriodDto("2026-01-01", "2026-12-01"), rating.Period);
        Assert.Null(rating.Score);
    }

    [Fact]
    public Task Handle_FailsForAnUnknownSupplier() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new GetSupplierSrmScorecardQuery(Guid.NewGuid(), new ProcurementPeriodInput())));

    [Fact]
    public async Task Handle_RejectsAMissingRequest()
    {
        var handler = _harness.Handler<GetSupplierSrmScorecardQuery, SrmSupplierRatingDto>();

        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }
}
