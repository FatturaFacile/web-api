// <copyright file="PurchasePriceCheckerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.PriceChecks;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class PurchasePriceCheckerTests : IDisposable
{
    private static readonly DateOnly Today = new(2026, 12, 1);
    private readonly ProcurementHarness _harness = new();
    private readonly Supplier _supplier;
    private readonly PurchaseOrder _order;
    private readonly SupplierCatalog _bolt;

    public PurchasePriceCheckerTests()
    {
        _supplier = _harness.AddSupplier("A", "Alpha");
        _order = _harness.AddCommittedOrder(_supplier.Id, "PO-1", "2026-12-01", 100m);
        _bolt = _harness.AddCatalog(_supplier.Id, "PN-1", "Bolt", c => c.SetInternalSku("SKU-1"));
        _ = _harness.AddPrice(_bolt.Id, 5m);
        _ = _harness.AddPricedLine(_order, 10m, 5m, 5m, _bolt.Id, "Hex bolt");
    }

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Check_APriceThatAgreesWithTheOrderAndTheListPriceIsOk()
    {
        var result = await CheckAsync(0m, Line("PN-1", null, 10m, 5m));

        var line = Assert.Single(result.Lines);
        Assert.Equal(new PriceCheckLineDto("PN-1", null, "10.0000", "5.0000", _harness.Repository<PurchaseOrderLine>().Items.Single().Id, "5.0000", "5.0000", "0.0000", "0.00", PriceCheckStatuses.Ok), line);
        Assert.False(result.HasDifferences);
        Assert.Equal(("0.00", _order.Id), (result.TolerancePercent, result.PurchaseOrderId));
    }

    [Theory]
    [InlineData(5.5, 0, PriceCheckStatuses.AboveOrder)]
    [InlineData(5.5, 5, PriceCheckStatuses.AboveOrder)]
    [InlineData(5.5, 10, PriceCheckStatuses.Ok)]
    [InlineData(4.5, 0, PriceCheckStatuses.BelowOrder)]
    [InlineData(4.5, 10, PriceCheckStatuses.Ok)]
    public async Task Check_ComparesTheVariancePercentWithTheTolerance(double price, double tolerance, string status)
    {
        var result = await CheckAsync(Math.Round((decimal)tolerance, 8, MidpointRounding.ToEven), Line("PN-1", null, 10m, Math.Round((decimal)price, 8, MidpointRounding.ToEven)));

        Assert.Equal(status, Assert.Single(result.Lines).Status);
        Assert.Equal(!string.Equals(status, PriceCheckStatuses.Ok, StringComparison.Ordinal), result.HasDifferences);
    }

    [Fact]
    public async Task Check_AboveTheOrderReportsTheVarianceAndTheTolerance()
    {
        var result = await CheckAsync(2.5m, Line("PN-1", null, null, 5.5m));

        var line = Assert.Single(result.Lines);
        Assert.Equal(("0.5000", "10.00", "2.50", null), (line.VarianceAmount, line.VariancePercent, result.TolerancePercent, line.Quantity));
    }

    [Fact]
    public async Task Check_APriceAboveTheListPriceButAtTheOrderPriceIsAboveList()
    {
        var washer = _harness.AddCatalog(_supplier.Id, "PN-2", "Washer");
        _ = _harness.AddPrice(washer.Id, 3m);
        _ = _harness.AddPricedLine(_order, 4m, 4m, 3m, washer.Id, "Washer");

        var result = await CheckAsync(0m, Line("PN-2", null, null, 4m));

        var line = Assert.Single(result.Lines);
        Assert.Equal((PriceCheckStatuses.AboveList, "3.0000"), (line.Status, line.ListUnitPrice));
        Assert.True(result.HasDifferences);
    }

    [Fact]
    public async Task Check_TheInternalSkuMatchesToo()
    {
        var result = await CheckAsync(0m, Line("SKU-1", null, null, 5m));

        Assert.Equal(PriceCheckStatuses.Ok, Assert.Single(result.Lines).Status);
    }

    [Fact]
    public async Task Check_ALineWithoutAMatchingCodeMatchesByDescriptionIgnoringCaseAndSpaces()
    {
        var result = await CheckAsync(0m, Line("ZZZ", "  HEX BOLT ", null, 5m));

        Assert.NotNull(Assert.Single(result.Lines).PurchaseOrderLineId);
    }

    [Fact]
    public async Task Check_ALineThatMatchesNothingIsUnmatched()
    {
        var result = await CheckAsync(0m, Line("ZZZ", "Unknown", 2m, 9.99999m));

        var line = Assert.Single(result.Lines);
        Assert.Equal(new PriceCheckLineDto("ZZZ", "Unknown", "2.0000", "9.9999", null, null, null, null, null, PriceCheckStatuses.Unmatched), line);
        Assert.True(result.HasDifferences);
    }

    [Fact]
    public async Task Check_ALineWithoutCodeOrDescriptionIsUnmatched()
    {
        var result = await CheckAsync(0m, new PriceCheckLineInput { UnitPrice = 1m });

        Assert.Equal(PriceCheckStatuses.Unmatched, Assert.Single(result.Lines).Status);
    }

    [Fact]
    public async Task Check_TheListPriceFollowsTheQuantityBreakOfTheInvoiceLine()
    {
        _ = _harness.AddPrice(_bolt.Id, 3m, minQuantity: 20m);

        var small = await CheckAsync(0m, Line("PN-1", null, null, 5m));
        var large = await CheckAsync(0m, Line("PN-1", null, 25m, 5m));

        Assert.Equal(("5.0000", PriceCheckStatuses.Ok), (small.Lines[0].ListUnitPrice, small.Lines[0].Status));
        Assert.Equal(("3.0000", PriceCheckStatuses.AboveList), (large.Lines[0].ListUnitPrice, large.Lines[0].Status));
    }

    [Fact]
    public async Task Check_AListPriceThatIsNotValidOnTheDayDoesNotApply()
    {
        var later = _harness.AddCatalog(_supplier.Id, "PN-3", "Nut");
        _ = _harness.AddPrice(later.Id, 1m, "2026-12-10");
        _ = _harness.AddPricedLine(_order, 1m, 2m, null, later.Id, "Nut");

        var before = await CheckAsync(0m, Line("PN-3", null, null, 2m));
        var after = await _harness.Service<PurchasePriceChecker>().CheckAsync(_order, [Line("PN-3", null, null, 2m)], 0m, new DateOnly(2026, 12, 10), CancellationToken.None);

        Assert.Null(before.Lines[0].ListUnitPrice);
        Assert.Equal(PriceCheckStatuses.Ok, before.Lines[0].Status);
        Assert.Equal("1.0000", after.Lines[0].ListUnitPrice);
        Assert.Equal(PriceCheckStatuses.AboveList, after.Lines[0].Status);
    }

    [Fact]
    public async Task Check_AZeroOrderPriceHasNoVariancePercent()
    {
        var free = _harness.AddOrder(_supplier.Id, "PO-FREE", "2026-12-01");
        _ = _harness.AddPricedLine(free, 1m, 0m, null, null, "Sample");

        var result = await _harness.Service<PurchasePriceChecker>().CheckAsync(free, [Line(null, "Sample", null, 1m)], 0m, Today, CancellationToken.None);

        var line = Assert.Single(result.Lines);
        Assert.Equal(("0.00", "1.0000"), (line.VariancePercent, line.VarianceAmount));
        Assert.Equal(PriceCheckStatuses.Ok, line.Status);
    }

    [Fact]
    public async Task Check_ALineWithoutACatalogueEntryHasNoListPrice()
    {
        _ = _harness.AddPricedLine(_order, 1m, 7m, null, null, "Service");

        var result = await CheckAsync(0m, Line(null, "Service", null, 7m));

        var line = Assert.Single(result.Lines);
        Assert.Null(line.ListUnitPrice);
        Assert.Equal(PriceCheckStatuses.Ok, line.Status);
    }

    [Fact]
    public async Task Check_RejectsMissingArguments()
    {
        var checker = _harness.Service<PurchasePriceChecker>();

        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => checker.CheckAsync(null!, [], 0m, Today, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => checker.CheckAsync(_order, null!, 0m, Today, CancellationToken.None));
    }

    private static PriceCheckLineInput Line(string? code, string? description, decimal? quantity, decimal price) =>
        new() { Code = code, Description = description, Quantity = quantity, UnitPrice = price };

    private Task<PriceCheckDto> CheckAsync(decimal tolerance, params PriceCheckLineInput[] lines) =>
        _harness.Service<PurchasePriceChecker>().CheckAsync(_order, lines, tolerance, Today, CancellationToken.None);
}
