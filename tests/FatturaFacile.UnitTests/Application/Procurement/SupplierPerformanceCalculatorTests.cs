// <copyright file="SupplierPerformanceCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Performance;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class SupplierPerformanceCalculatorTests : IDisposable
{
    private static readonly ProcurementPeriod Year = new(new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));

    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task MetricsAsync_HasNoFiguresWithoutReceipts()
    {
        var supplier = _harness.AddSupplier();

        var metrics = await Calculator().MetricsAsync(supplier, Year, CancellationToken.None);

        Assert.Null(metrics.OnTimeDeliveryRate);
        Assert.Null(metrics.QualityAcceptanceRate);
        Assert.Null(metrics.PriceCompetitivenessScore);
        Assert.Null(metrics.OverallScore);
        Assert.Null(metrics.OverallRating);
        Assert.Equal(0, metrics.ReceiptLines);
        Assert.Equal(0, metrics.OrderLines);
    }

    [Fact]
    public async Task MetricsAsync_RatesAReceiptThatArrivedByTheDueDateAsPerfect()
    {
        var supplier = _harness.AddSupplier();
        var order = _harness.AddOrder(supplier.Id, "PO-1", "2026-01-01", due: "2026-02-01");
        _ = _harness.AddReceipt(supplier.Id, order.Id, "2026-02-01", 4m, 6m);

        var metrics = await Calculator().MetricsAsync(supplier, Year, CancellationToken.None);

        Assert.Equal(100m, metrics.OnTimeDeliveryRate);
        Assert.Equal(100m, metrics.QualityAcceptanceRate);
        Assert.Equal(100m, metrics.OverallScore);
        Assert.Equal("A", metrics.OverallRating);
        Assert.Equal(2, metrics.ReceiptLines);
    }

    [Fact]
    public async Task MetricsAsync_CountsALateReceiptLineAgainstTheOnTimeRate()
    {
        var supplier = _harness.AddSupplier();
        var order = _harness.AddOrder(supplier.Id, "PO-1", "2026-01-01", due: "2026-02-01");
        _ = _harness.AddReceipt(supplier.Id, order.Id, "2026-01-20", 5m);
        _ = _harness.AddReceipt(supplier.Id, order.Id, "2026-02-10", 5m);

        var metrics = await Calculator().MetricsAsync(supplier, Year, CancellationToken.None);

        Assert.Equal(50m, metrics.OnTimeDeliveryRate);
        Assert.Equal(100m, metrics.QualityAcceptanceRate);
        Assert.Equal(75m, metrics.OverallScore);
        Assert.Equal("B", metrics.OverallRating);
    }

    [Fact]
    public async Task MetricsAsync_RatesEveryLateLineZeroAndTheOverallScoreAsD()
    {
        var supplier = _harness.AddSupplier();
        var order = _harness.AddOrder(supplier.Id, "PO-1", "2026-01-01", due: "2026-01-10");
        _ = _harness.AddReceipt(supplier.Id, order.Id, "2026-03-01", 5m);

        var metrics = await Calculator().MetricsAsync(supplier, Year, CancellationToken.None);

        Assert.Equal(0m, metrics.OnTimeDeliveryRate);
        Assert.Equal(50m, metrics.OverallScore);
        Assert.Equal("D", metrics.OverallRating);
    }

    [Fact]
    public async Task MetricsAsync_TreatsAReceiptWithoutAnOrderOrWithoutADueDateAsOnTime()
    {
        var supplier = _harness.AddSupplier();
        var undated = _harness.AddOrder(supplier.Id, "PO-1", "2026-01-01");
        _ = _harness.AddReceipt(supplier.Id, orderId: null, "2026-05-01", 1m);
        _ = _harness.AddReceipt(supplier.Id, undated.Id, "2026-05-02", 1m);

        var metrics = await Calculator().MetricsAsync(supplier, Year, CancellationToken.None);

        Assert.Equal(100m, metrics.OnTimeDeliveryRate);
        Assert.Equal(2, metrics.ReceiptLines);
    }

    [Fact]
    public async Task MetricsAsync_IgnoresReceiptsOutsideThePeriodAndOfOtherSuppliers()
    {
        var supplier = _harness.AddSupplier("SUP-1");
        var other = _harness.AddSupplier("SUP-2");
        _ = _harness.AddReceipt(supplier.Id, orderId: null, "2025-12-31", 1m);
        _ = _harness.AddReceipt(supplier.Id, orderId: null, "2027-01-01", 1m);
        _ = _harness.AddReceipt(other.Id, orderId: null, "2026-06-01", 1m);

        var metrics = await Calculator().MetricsAsync(supplier, Year, CancellationToken.None);

        Assert.Equal(0, metrics.ReceiptLines);
        Assert.Null(metrics.OverallScore);
    }

    [Fact]
    public async Task MetricsAsync_HasNoQualityFigureForAReceiptWithoutLines()
    {
        var supplier = _harness.AddSupplier();
        _ = _harness.AddReceipt(supplier.Id, orderId: null, "2026-05-01");

        var metrics = await Calculator().MetricsAsync(supplier, Year, CancellationToken.None);

        Assert.Null(metrics.OnTimeDeliveryRate);
        Assert.Null(metrics.QualityAcceptanceRate);
        Assert.Null(metrics.OverallRating);
    }

    [Fact]
    public async Task MetricsAsync_RejectsMissingArguments()
    {
        var supplier = _harness.AddSupplier();
        var calculator = Calculator();

        await Assert.ThrowsAsync<ArgumentNullException>(() => calculator.MetricsAsync(null!, Year, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => calculator.MetricsAsync(supplier, null!, CancellationToken.None));
    }

    private SupplierPerformanceCalculator Calculator() => _harness.Service<SupplierPerformanceCalculator>();
}
