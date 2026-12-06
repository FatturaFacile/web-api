// <copyright file="SrmDashboardBuilderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Performance;
using FatturaFacile.Application.Procurement.Srm;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class SrmDashboardBuilderTests : IDisposable
{
    private static readonly DateOnly Today = new(2026, 12, 1);
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Build_ComposesEverySectionOfTheDashboard()
    {
        var alpha = _harness.AddSupplier("A", "Alpha");
        var beta = _harness.AddSupplier("B", "Beta");
        var first = _harness.AddCommittedOrder(alpha.Id, "PO-1", "2026-11-01", 100m, due: "2026-11-15");
        _ = _harness.AddPricedLine(first, 5m, 20m);
        var second = _harness.AddCommittedOrder(alpha.Id, "PO-2", "2026-11-02", 50m, due: "2026-12-30");
        _ = _harness.AddPricedLine(second, 5m, 10m);
        var third = _harness.AddCommittedOrder(beta.Id, "PO-3", "2026-11-03", 10m, due: "2026-11-20");
        _ = _harness.AddPricedLine(third, 1m, 10m);
        var period = ProcurementPeriod.Resolve(new ProcurementPeriodInput { From = new Optional<string?>("2026-11-01"), To = new Optional<string?>("2026-11-30") }, Today);

        var dashboard = await _harness.Service<SrmDashboardBuilder>().BuildAsync(period, Today, CancellationToken.None);

        Assert.Equal(new SrmPeriodDto("2026-11-01", "2026-11-30"), dashboard.Period);
        Assert.Equal((3, 2), (dashboard.Orders.Open, dashboard.Orders.Overdue));
        Assert.Equal("160.00", dashboard.Orders.OpenValue["EUR"]);
        Assert.Equal("110.00", dashboard.Orders.OverdueValue["EUR"]);
        Assert.Equal(["PO-1", "PO-3"], dashboard.Orders.OverdueList.Select(o => o.PoNumber).Order(StringComparer.Ordinal));
        Assert.All(dashboard.Orders.OverdueList, o => Assert.False(string.IsNullOrEmpty(o.SupplierName)));
        Assert.Equal(["Alpha", "Beta"], dashboard.Spend.BySupplier.Select(r => r.Label).Order(StringComparer.Ordinal));
        Assert.Empty(dashboard.Scorecards.Top);
        Assert.Equal(0, dashboard.Requisitions.PendingApproval);
        Assert.Equal(0, dashboard.BlockedInvoices.Count);
        Assert.Equal(2, dashboard.Suppliers.ByQualification.Values.Sum());
    }

    [Fact]
    public async Task Build_RatedSuppliersAppearAsTopAndBottomScorecards()
    {
        var supplier = _harness.AddSupplier("A", "Alpha");
        var order = _harness.AddOrder(supplier.Id, "PO-1", "2026-01-01", due: "2026-02-01");
        _ = _harness.AddReceipt(supplier.Id, order.Id, "2026-01-20", 10m);
        var period = ProcurementPeriod.Resolve(new ProcurementPeriodInput { From = new Optional<string?>("2026-01-01"), To = new Optional<string?>("2026-06-30") }, Today);

        var dashboard = await _harness.Service<SrmDashboardBuilder>().BuildAsync(period, Today, CancellationToken.None);

        Assert.Equal(supplier.Id, Assert.Single(dashboard.Scorecards.Top).SupplierId);
        Assert.Equal(supplier.Id, Assert.Single(dashboard.Scorecards.Bottom).SupplierId);
        Assert.Empty(dashboard.Orders.OverdueList);
        Assert.Empty(dashboard.Orders.OpenValue);
    }

    [Fact]
    public Task Build_RejectsAMissingPeriod() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Service<SrmDashboardBuilder>().BuildAsync(null!, Today, CancellationToken.None));
}
