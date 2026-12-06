// <copyright file="GetProcurementPriceVarianceQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Analytics;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class GetProcurementPriceVarianceQueryHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_ComparesTheOrderedPricesOfTheRequestedPeriod()
    {
        var alpha = _harness.AddSupplier("A", "Alpha");
        var catalog = _harness.AddCatalog(alpha.Id, "PN-1", "Bolt");
        var inside = _harness.AddCommittedOrder(alpha.Id, "PO-1", "2026-03-01", 0m);
        _ = _harness.AddPricedLine(inside, 10m, 12m, 10m, catalog.Id);
        var outside = _harness.AddCommittedOrder(alpha.Id, "PO-2", "2026-09-01", 0m);
        _ = _harness.AddPricedLine(outside, 10m, 50m, 10m, catalog.Id);
        var input = new ProcurementPeriodInput { From = Opt.S("2026-01-01"), To = Opt.S("2026-06-30") };

        var rows = await _harness.Send(new GetProcurementPriceVarianceQuery(input));

        var row = Assert.Single(rows);
        Assert.Equal("20.00", row.VarianceAmount);
        Assert.Equal("20.00", row.VariancePercent);
    }

    [Fact]
    public async Task Handle_IsEmptyWithoutOrders() =>
        Assert.Empty(await _harness.Send(new GetProcurementPriceVarianceQuery(new ProcurementPeriodInput())));

    [Fact]
    public Task Handle_RejectsAMissingRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Handler<GetProcurementPriceVarianceQuery, IReadOnlyList<PriceVarianceRowDto>>().Handle(null!, CancellationToken.None));
}
