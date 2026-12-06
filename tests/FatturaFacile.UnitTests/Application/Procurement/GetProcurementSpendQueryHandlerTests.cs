// <copyright file="GetProcurementSpendQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Analytics;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class GetProcurementSpendQueryHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_SumsTheSpendOfTheRequestedPeriodByTheRequestedDimension()
    {
        var alpha = _harness.AddSupplier("A", "Alpha");
        _ = _harness.AddCommittedOrder(alpha.Id, "PO-1", "2026-03-01", 100m);
        _ = _harness.AddCommittedOrder(alpha.Id, "PO-2", "2026-09-01", 25m);
        var input = new ProcurementPeriodInput { From = Opt.S("2026-01-01"), To = Opt.S("2026-06-30"), Dimension = Opt.S("supplier") };

        var rows = await _harness.Send(new GetProcurementSpendQuery(input));

        Assert.Equal(new SpendRowDto(alpha.Id.ToString(), "Alpha", 1, "100.00"), Assert.Single(rows));
    }

    [Fact]
    public async Task Handle_DefaultsTheWindowFromTheStartOfTheYearToToday()
    {
        var alpha = _harness.AddSupplier("A", "Alpha");
        _ = _harness.AddCommittedOrder(alpha.Id, "PO-1", "2026-01-01", 10m);
        _ = _harness.AddCommittedOrder(alpha.Id, "PO-2", "2026-12-01", 20m);
        _ = _harness.AddCommittedOrder(alpha.Id, "PO-3", "2026-12-02", 40m);

        var rows = await _harness.Send(new GetProcurementSpendQuery(new ProcurementPeriodInput()));

        Assert.Equal("30.00", Assert.Single(rows).Spend);
    }

    [Fact]
    public Task Handle_RejectsAMissingRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Handler<GetProcurementSpendQuery, IReadOnlyList<SpendRowDto>>().Handle(null!, CancellationToken.None));
}
