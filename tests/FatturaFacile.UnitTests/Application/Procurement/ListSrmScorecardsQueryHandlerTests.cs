// <copyright file="ListSrmScorecardsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Performance;
using FatturaFacile.Application.Procurement.Srm;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ListSrmScorecardsQueryHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_RanksTheSuppliersOfThePeriodAndPagesThem()
    {
        var first = _harness.AddSupplier("A", "Alpha");
        var order = _harness.AddOrder(first.Id, "PO-1", "2026-01-01", due: "2026-02-01");
        _ = _harness.AddReceipt(first.Id, order.Id, "2026-01-20", 10m);
        var second = _harness.AddSupplier("B", "Beta");
        _ = _harness.AddOrder(second.Id, "PO-2", "2026-02-01");
        var period = new ProcurementPeriodInput { From = new Optional<string?>("2026-01-01"), To = new Optional<string?>("2026-06-30") };

        var page = await _harness.Send(new ListSrmScorecardsQuery(period, null, null, null, null, "1", "1"));

        Assert.Equal((2, 2), (page.Total, page.LastPage));
        Assert.Equal("Alpha", Assert.Single(page.Items).SupplierName);
    }

    [Fact]
    public async Task Handle_DefaultsTheWindowToTheYearSoFar()
    {
        var supplier = _harness.AddSupplier();
        _ = _harness.AddOrder(supplier.Id, "PO-1", "2026-03-01");

        var page = await _harness.Send(new ListSrmScorecardsQuery(new ProcurementPeriodInput(), null, null, null, null, null, null));

        Assert.Equal(new SrmPeriodDto("2026-01-01", "2026-12-01"), Assert.Single(page.Items).Period);
    }

    [Fact]
    public Task Handle_RejectsAMissingRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Handler<ListSrmScorecardsQuery, GridPagedResult<SrmSupplierRatingDto>>().Handle(null!, CancellationToken.None));
}
