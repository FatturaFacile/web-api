// <copyright file="ProcurementAnalyticsReaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Analytics;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ProcurementAnalyticsReaderTests : IDisposable
{
    private static readonly ProcurementPeriod Year = new(new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Spend_GroupsBySupplierConvertsTheRateAndRanksTheLargestFirst()
    {
        var alpha = _harness.AddSupplier("A", "Alpha");
        var beta = _harness.AddSupplier("B", "Beta");
        _ = _harness.AddCommittedOrder(alpha.Id, "PO-1", "2026-03-01", 100m);
        _ = _harness.AddCommittedOrder(alpha.Id, "PO-2", "2026-04-01", 50m, rate: 2m);
        _ = _harness.AddCommittedOrder(beta.Id, "PO-3", "2026-05-01", 500m, PurchaseOrderStatus.Closed);
        _ = _harness.AddOrder(beta.Id, "PO-4", "2026-05-02");
        _ = _harness.AddCommittedOrder(beta.Id, "PO-5", "2025-12-31", 900m);

        var rows = await _harness.Service<ProcurementAnalyticsReader>().SpendAsync(Year, ProcurementAnalyticsReader.SupplierDimension, CancellationToken.None);

        Assert.Equal(2, rows.Count);
        Assert.Equal(new SpendRowDto(beta.Id.ToString(), "Beta", 1, "500.00"), rows[0]);
        Assert.Equal(new SpendRowDto(alpha.Id.ToString(), "Alpha", 2, "200.00"), rows[1]);
    }

    [Fact]
    public async Task Spend_AnUnknownDimensionGroupsBySupplier()
    {
        var alpha = _harness.AddSupplier("A", "Alpha");
        _ = _harness.AddCommittedOrder(alpha.Id, "PO-1", "2026-03-01", 10m);

        var rows = await _harness.Service<ProcurementAnalyticsReader>().SpendAsync(Year, "nonsense", CancellationToken.None);

        Assert.Equal("Alpha", Assert.Single(rows).Label);
    }

    [Fact]
    public async Task Spend_ByCategoryGroupsTheSuppliersWithoutOneUnderANullKey()
    {
        var category = _harness.AddCategory("RAW", "Raw materials");
        var alpha = _harness.AddSupplier("A", "Alpha");
        alpha.SetCategory(category.Id);
        var beta = _harness.AddSupplier("B", "Beta");
        _ = _harness.AddCommittedOrder(alpha.Id, "PO-1", "2026-03-01", 100m);
        _ = _harness.AddCommittedOrder(beta.Id, "PO-2", "2026-03-02", 300m);

        var rows = await _harness.Service<ProcurementAnalyticsReader>().SpendAsync(Year, ProcurementAnalyticsReader.CategoryDimension, CancellationToken.None);

        Assert.Equal(new SpendRowDto(null, null, 1, "300.00"), rows[0]);
        Assert.Equal(new SpendRowDto(category.Id.ToString(), "Raw materials", 1, "100.00"), rows[1]);
    }

    [Fact]
    public async Task Spend_ByCostCenterUsesTheCostCenterAsKeyAndLabel()
    {
        var alpha = _harness.AddSupplier("A", "Alpha");
        var center = Guid.NewGuid();
        _ = _harness.AddCommittedOrder(alpha.Id, "PO-1", "2026-03-01", 100m, costCenter: center);
        _ = _harness.AddCommittedOrder(alpha.Id, "PO-2", "2026-03-02", 40m);

        var rows = await _harness.Service<ProcurementAnalyticsReader>().SpendAsync(Year, ProcurementAnalyticsReader.CostCenterDimension, CancellationToken.None);

        Assert.Equal(new SpendRowDto(center.ToString(), center.ToString(), 1, "100.00"), rows[0]);
        Assert.Equal(new SpendRowDto(null, null, 1, "40.00"), rows[1]);
    }

    [Fact]
    public async Task Spend_RejectsAMissingPeriod() =>
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Service<ProcurementAnalyticsReader>().SpendAsync(null!, null, CancellationToken.None));

    [Fact]
    public async Task OpenOrders_ListsTheValueStillToReceiveByExpectedDay()
    {
        var alpha = _harness.AddSupplier("A", "Alpha");
        var late = _harness.AddCommittedOrder(alpha.Id, "PO-1", "2026-11-01", 0m, due: "2026-11-30");
        _harness.AddPricedLine(late, 10m, 5m).RecordReceived(4m, 4m, closed: false);
        var soon = _harness.AddCommittedOrder(alpha.Id, "PO-2", "2026-11-02", 0m, PurchaseOrderStatus.Sent, due: "2026-12-20");
        _ = _harness.AddPricedLine(soon, 2m, 10m);
        _harness.AddPricedLine(soon, 3m, 100m).RecordReceived(3m, 3m, closed: true);
        var undated = _harness.AddCommittedOrder(alpha.Id, "PO-3", "2026-11-03", 0m, PurchaseOrderStatus.PartiallyReceived);
        _ = _harness.AddPricedLine(undated, 1m, 7m);
        var allClosed = _harness.AddCommittedOrder(alpha.Id, "PO-4", "2026-11-04", 0m, due: "2026-12-05");
        _harness.AddPricedLine(allClosed, 1m, 1m).RecordReceived(1m, 1m, closed: true);
        _ = _harness.AddCommittedOrder(alpha.Id, "PO-5", "2026-11-05", 0m, PurchaseOrderStatus.Confirmed, due: "2026-12-06");

        var rows = await _harness.Service<ProcurementAnalyticsReader>().OpenOrdersAsync(new DateOnly(2026, 12, 1), CancellationToken.None);

        Assert.Equal(["PO-3", "PO-1", "PO-2"], rows.Select(r => r.PoNumber));
        Assert.Equal(["7.00", "30.00", "20.00"], rows.Select(r => r.OpenValue));
        Assert.Equal([false, true, false], rows.Select(r => r.IsOverdue));
        Assert.Null(rows[0].ExpectedDeliveryDate);
    }

    [Fact]
    public async Task OpenOrders_AreEmptyWithoutOpenOrders()
    {
        var alpha = _harness.AddSupplier("A", "Alpha");
        _ = _harness.AddOrder(alpha.Id, "PO-1", "2026-11-01");

        var rows = await _harness.Service<ProcurementAnalyticsReader>().OpenOrdersAsync(new DateOnly(2026, 12, 1), CancellationToken.None);

        Assert.Empty(rows);
    }

    [Fact]
    public async Task PriceVariance_ComparesTheOrderedPricesWithTheListPricePerCatalogueEntry()
    {
        var alpha = _harness.AddSupplier("A", "Alpha");
        var catalog = _harness.AddCatalog(alpha.Id, "PN-1", "Bolt");
        var first = _harness.AddCommittedOrder(alpha.Id, "PO-1", "2026-03-01", 0m);
        _ = _harness.AddPricedLine(first, 10m, 12m, 10m, catalog.Id);
        var second = _harness.AddCommittedOrder(alpha.Id, "PO-2", "2026-03-02", 0m, PurchaseOrderStatus.Sent);
        _ = _harness.AddPricedLine(second, 5m, 10m, 10m, catalog.Id);
        _ = _harness.AddPricedLine(second, 5m, 10m, listPrice: null, catalogId: catalog.Id);
        _ = _harness.AddPricedLine(second, 5m, 10m, 8m);
        var draft = _harness.AddOrder(alpha.Id, "PO-3", "2026-03-03");
        _ = _harness.AddPricedLine(draft, 5m, 99m, 1m, catalog.Id);

        var rows = await _harness.Service<ProcurementAnalyticsReader>().PriceVarianceAsync(Year, CancellationToken.None);

        var row = Assert.Single(rows);
        Assert.Equal(new PriceVarianceRowDto(catalog.Id, alpha.Id, "Bolt", "15.0000", "170.00", "150.00", "20.00", "13.33"), row);
    }

    [Fact]
    public async Task PriceVariance_IsEmptyWithoutCommittedOrdersOrCatalogueLines()
    {
        var alpha = _harness.AddSupplier("A", "Alpha");
        var reader = _harness.Service<ProcurementAnalyticsReader>();
        Assert.Empty(await reader.PriceVarianceAsync(Year, CancellationToken.None));

        var order = _harness.AddCommittedOrder(alpha.Id, "PO-1", "2026-03-01", 0m);
        _ = _harness.AddPricedLine(order, 1m, 1m, 1m);

        Assert.Empty(await reader.PriceVarianceAsync(Year, CancellationToken.None));
    }

    [Fact]
    public async Task PriceVariance_RejectsAMissingPeriod() =>
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Service<ProcurementAnalyticsReader>().PriceVarianceAsync(null!, CancellationToken.None));
}
