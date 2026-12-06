// <copyright file="SupplierScorecardBuilderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using System.Text.Json;
using FatturaFacile.Application.Procurement.Suppliers;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class SupplierScorecardBuilderTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task BuildAsync_RatesAQuarterWithoutOrdersAsPerfect()
    {
        var supplier = _harness.AddSupplier();

        var card = await Builder().BuildAsync(supplier, 2026, 1, CancellationToken.None);

        Assert.Equal(100m, card.OtifPercentage);
        Assert.Equal(SupplierScorecard.LowRisk, card.RiskLevel);
        Assert.Equal(0, Data(card).GetProperty("total_orders").GetInt32());
        Assert.Same(card, Assert.Single(_harness.Repository<SupplierScorecard>().Items));
    }

    [Fact]
    public async Task BuildAsync_StampsTheTenantTheCompanyAndTheAvlFlag()
    {
        var supplier = _harness.AddSupplier(configure: s => s.Approve());

        var card = await Builder().BuildAsync(supplier, 2026, 1, CancellationToken.None);

        Assert.Equal(_harness.Tenant, card.TenantId);
        Assert.Equal(supplier.CompanyId, card.CompanyId);
        Assert.True(card.IsAvlActive);
        Assert.Equal((supplier.Id, 2026, 1), (card.SupplierId, card.Year, card.Quarter));
    }

    [Fact]
    public async Task BuildAsync_CountsTheOrdersWhoseFirstReceiptArrivedByTheDueDate()
    {
        var supplier = _harness.AddSupplier();
        var onTime = _harness.AddOrder(supplier.Id, "PO-1", "2026-01-10", due: "2026-02-01");
        _ = _harness.AddReceipt(supplier.Id, onTime.Id, "2026-01-25", 1m);
        _ = _harness.AddReceipt(supplier.Id, onTime.Id, "2026-02-20", 1m);
        var late = _harness.AddOrder(supplier.Id, "PO-2", "2026-01-11", due: "2026-02-01");
        _ = _harness.AddReceipt(supplier.Id, late.Id, "2026-02-15", 1m);
        var undated = _harness.AddOrder(supplier.Id, "PO-3", "2026-01-12");
        _ = _harness.AddReceipt(supplier.Id, undated.Id, "2026-03-15", 1m);
        _ = _harness.AddOrder(supplier.Id, "PO-4", "2026-01-13", due: "2026-02-01");

        var card = await Builder().BuildAsync(supplier, 2026, 1, CancellationToken.None);

        Assert.Equal(50m, card.OtifPercentage);
        Assert.Equal(SupplierScorecard.HighRisk, card.RiskLevel);
        var data = Data(card);
        Assert.Equal(4, data.GetProperty("total_orders").GetInt32());
        Assert.Equal(2, data.GetProperty("on_time_orders").GetInt32());
        Assert.Equal("2026-01-01", data.GetProperty("period_start").GetString());
        Assert.Equal("2026-03-31", data.GetProperty("period_end").GetString());
    }

    [Fact]
    public async Task BuildAsync_IgnoresOrdersOfOtherQuartersAndSuppliers()
    {
        var supplier = _harness.AddSupplier("SUP-1");
        var other = _harness.AddSupplier("SUP-2");
        _ = _harness.AddOrder(supplier.Id, "PO-1", "2026-04-01");
        _ = _harness.AddOrder(supplier.Id, "PO-2", "2025-12-31");
        _ = _harness.AddOrder(other.Id, "PO-3", "2026-02-01");

        var card = await Builder().BuildAsync(supplier, 2026, 1, CancellationToken.None);

        Assert.Equal(0, Data(card).GetProperty("total_orders").GetInt32());
        Assert.Equal(100m, card.OtifPercentage);
    }

    [Theory]
    [InlineData(1, "2026-01-01", "2026-03-31")]
    [InlineData(2, "2026-04-01", "2026-06-30")]
    [InlineData(3, "2026-07-01", "2026-09-30")]
    [InlineData(4, "2026-10-01", "2026-12-31")]
    [InlineData(0, "2026-01-01", "2026-03-31")]
    [InlineData(-7, "2026-01-01", "2026-03-31")]
    [InlineData(5, "2026-10-01", "2026-12-31")]
    [InlineData(int.MaxValue, "2026-10-01", "2026-12-31")]
    [InlineData(int.MinValue, "2026-01-01", "2026-03-31")]
    public async Task BuildAsync_DerivesTheCalendarQuarterFromTheNumberTheClientSent(int quarter, string from, string to)
    {
        var supplier = _harness.AddSupplier();

        var card = await Builder().BuildAsync(supplier, 2026, quarter, CancellationToken.None);

        Assert.Equal(quarter, card.Quarter);
        var data = Data(card);
        Assert.Equal(from, data.GetProperty("period_start").GetString());
        Assert.Equal(to, data.GetProperty("period_end").GetString());
    }

    [Fact]
    public async Task BuildAsync_OverwritesTheScorecardOfTheSameQuarter()
    {
        var supplier = _harness.AddSupplier();
        var first = await Builder().BuildAsync(supplier, 2026, 1, CancellationToken.None);
        _ = _harness.AddOrder(supplier.Id, "PO-1", "2026-01-10", due: "2026-02-01");

        var second = await Builder().BuildAsync(supplier, 2026, 1, CancellationToken.None);

        Assert.Same(first, second);
        Assert.Single(_harness.Repository<SupplierScorecard>().Items);
        Assert.Equal(0m, second.OtifPercentage);
    }

    [Fact]
    public async Task BuildAsync_KeepsAScorecardPerQuarter()
    {
        var supplier = _harness.AddSupplier();

        _ = await Builder().BuildAsync(supplier, 2026, 1, CancellationToken.None);
        _ = await Builder().BuildAsync(supplier, 2026, 2, CancellationToken.None);

        Assert.Equal(2, _harness.Repository<SupplierScorecard>().Items.Count);
    }

    [Fact]
    public async Task BuildAsync_FallsBackToTheListedRowWhenItCannotBeReloaded()
    {
        var supplier = _harness.AddSupplier();
        var listed = new SupplierScorecard(supplier.Id, 2026, 1);
        var scorecards = new Mock<IRepository<SupplierScorecard>>();
        _ = scorecards
            .Setup(r => r.ListAsync(It.IsAny<Expression<Func<SupplierScorecard, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([listed]);
        _ = scorecards
            .Setup(r => r.GetByIdAsync(listed.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((SupplierScorecard?)null);
        var builder = new SupplierScorecardBuilder(
            _harness.Repository<PurchaseOrder>(),
            _harness.Repository<GoodsReceipt>(),
            scorecards.Object,
            _harness.TenantProvider.Object);

        var card = await builder.BuildAsync(supplier, 2026, 1, CancellationToken.None);

        Assert.Same(listed, card);
        scorecards.Verify(r => r.AddAsync(It.IsAny<SupplierScorecard>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public Task BuildAsync_RejectsAMissingSupplier() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Builder().BuildAsync(null!, 2026, 1, CancellationToken.None));

    private static JsonElement Data(SupplierScorecard card) => JsonElement.Parse(card.ScorecardData);

    private SupplierScorecardBuilder Builder() => _harness.Service<SupplierScorecardBuilder>();
}
