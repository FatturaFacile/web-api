// <copyright file="GetProcurementOpenOrdersQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Analytics;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class GetProcurementOpenOrdersQueryHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_FlagsTheOrdersWhoseExpectedDayIsPastTheTenantToday()
    {
        var alpha = _harness.AddSupplier("A", "Alpha");
        var order = _harness.AddCommittedOrder(alpha.Id, "PO-1", "2026-11-01", 0m, due: "2026-11-30");
        _ = _harness.AddPricedLine(order, 4m, 2m);
        _harness.Today = new DateOnly(2026, 11, 30);

        var rows = await _harness.Send(new GetProcurementOpenOrdersQuery());

        Assert.False(Assert.Single(rows).IsOverdue);

        _harness.Today = new DateOnly(2026, 12, 1);

        Assert.True(Assert.Single(await _harness.Send(new GetProcurementOpenOrdersQuery())).IsOverdue);
    }

    [Fact]
    public Task Handle_RejectsAMissingRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Handler<GetProcurementOpenOrdersQuery, IReadOnlyList<OpenOrderDto>>().Handle(null!, CancellationToken.None));
}
